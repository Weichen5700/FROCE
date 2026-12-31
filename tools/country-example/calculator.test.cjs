const {test} = require('node:test');
const assert = require('node:assert/strict');
const {allocate,stress,checks,project} = require('../../RoceTool.Web/wwwroot/country-example/calculator.js');
const entries = () => [['USA',30,'USD'],['TWN',10,'TWD'],['IND',7,'USD'],['CHN',5,'USD'],['VNM',3,'USD'],['IDN',0,'USD'],['CASH',45,'TWD']].map(([id,weight,quoteCurrency])=>({id,weight,quoteCurrency}));
test('confirmed one-million example sums to exact budget and retains zero allocation',()=>{
  const a=allocate(1000000,entries());
  assert.equal(a.totalAmount,1000000);
  assert.equal(a.positions.find(x=>x.id==='USA').amount,300000);
  assert.equal(a.positions.find(x=>x.id==='IDN').amount,0);
  assert.deepEqual(checks(a),{equity:55,cash:45,usdBudget:45,satellite:15,warnings:[]});
});
test('FX compounds once with dollar instrument return',()=>{
  const a=allocate(1000000,entries());
  const r=stress(a,{usdReturn:-50,twdReturn:-50,fxReturn:-10});
  assert.ok(Math.abs(r.change+297500)<0.000001);
  assert.ok(Math.abs(r.returnPercent+29.75)<0.000001);
  assert.equal(r.rows.find(x=>x.id==='CASH').change,0);
});
test('severe joint stress can exceed the stated thirty-percent tolerance',()=>{
  const r=stress(allocate(1000000,entries()),{usdReturn:-60,twdReturn:-60,fxReturn:-10});
  assert.ok(Math.abs(r.returnPercent+34.8)<0.000001);
});
test('integer TWD allocation uses deterministic largest remainders without dropping money',()=>{
  const e=[{id:'A',weight:33.33,quoteCurrency:'TWD'},{id:'B',weight:33.33,quoteCurrency:'USD'},{id:'CASH',weight:33.34,quoteCurrency:'TWD'}];
  assert.equal(allocate(7,e).totalAmount,7);
  assert.deepEqual(allocate(7,e).positions.map(x=>x.amount),[2,2,3]);
});
for (const invalid of ['',null,undefined,NaN,Infinity,-1,100.001]) test(`invalid allocation input is never silently zero: ${String(invalid)}`,()=>{
  const e=entries();e[0].weight=invalid;assert.throws(()=>allocate(1000000,e));
});
test('invalid totals are rejected rather than normalized',()=>{
  const e=entries();e[0].weight=31;assert.throws(()=>allocate(1000000,e),/101/);
});
test('unknown currency and duplicate identities fail explicitly',()=>{
  const e=entries();e[0].quoteCurrency='UNKNOWN';assert.throws(()=>allocate(1000000,e));
  assert.throws(()=>allocate(1000000,[...entries(),entries()[0]]));
});
test('invalid budgets and shocks fail before a numeric result is presented',()=>{
  for(const b of [0,'',-10,1000000001,1.5]) assert.throws(()=>allocate(b,entries()));
  for(const n of ['',null,NaN,-101,301]) assert.throws(()=>stress(allocate(1000000,entries()),{usdReturn:n,twdReturn:0,fxReturn:0}));
});
test('manual concentration produces warnings without changing user weights',()=>{
  const e=entries();e[0].weight=50;e[6].weight=25;
  const a=allocate(1000000,e);
  assert.equal(a.positions[0].weight,50);assert.ok(checks(a).warnings.length>=2);
});
test('exact decimal weights do not create false risk-limit warnings',()=>{
  const e=[['USA',22.76,'TWD'],['TWN',9.89,'TWD'],['X',22.35,'TWD'],['CASH',45,'TWD']].map(([id,weight,quoteCurrency])=>({id,weight,quoteCurrency}));
  const c=checks(allocate(1000000,e));
  assert.equal(c.equity,55);assert.equal(c.cash,45);assert.deepEqual(c.warnings,[]);
});

const projection = overrides => ({years:10,usdAnnualReturn:0,twdAnnualReturn:0,cashAnnualReturn:0,fxReturn:0,...overrides});
const near = (actual,expected) => assert.ok(Math.abs(actual-expected)<0.000001,`${actual} != ${expected}`);
test('ten-year FX scenarios act on dollar tools, not the whole portfolio',()=>{
  const a=allocate(1000000,entries());
  for(const [fxReturn,expected] of [[-10,955000],[0,1000000],[10,1045000]]){
    const r=project(a,projection({fxReturn}));
    near(r.endValue,expected);near(r.fxImpact,expected-1000000);
    near(r.marketGain+r.cashGain+r.fxImpact,r.change);
  }
});
test('cumulative FX is applied once for the full holding period',()=>{
  const a=allocate(1000000,entries());
  near(project(a,projection({years:20,fxReturn:-10})).endValue,955000);
  near(project(a,projection({fxReturn:10})).fxAnnualizedPercent,0.9576582776886999);
  near(project(a,projection({fxReturn:-10})).fxAnnualizedPercent,-1.0480741793785535);
});
test('FX applies to compounded dollar assets and decomposition reconciles',()=>{
  const a=allocate(1000000,entries());const before=JSON.stringify(a);
  const r=project(a,projection({usdAnnualReturn:5,twdAnnualReturn:5,fxReturn:-10}));
  assert.ok(Math.abs(r.endValue-1272591.786008)<0.01);
  assert.ok(Math.abs(r.fxImpact+73300.258205)<0.01);
  near(r.marketGain+r.cashGain+r.fxImpact,r.change);
  assert.equal(JSON.stringify(a),before);
});
test('cash growth and TWD tools do not receive an extra dollar FX multiplier',()=>{
  const a=allocate(1000000,[{id:'TWN',weight:50,quoteCurrency:'TWD'},{id:'CASH',weight:50,quoteCurrency:'TWD'}]);
  const r=project(a,projection({twdAnnualReturn:5,cashAnnualReturn:2,fxReturn:-10}));
  near(r.fxImpact,0);
  near(r.cashGain,109497.20999737867);
  near(r.endValue,1423944.5233860998);
});
test('dollar assets lost before conversion have no remaining FX impact',()=>{
  const a=allocate(1000000,[{id:'USA',weight:100,quoteCurrency:'USD'}]);
  const r=project(a,projection({usdAnnualReturn:-100,fxReturn:10}));
  near(r.endValue,0);near(r.fxImpact,0);near(r.annualizedPercent,-100);
});
test('invalid long-term assumptions and unsafe monetary outputs fail explicitly',()=>{
  const a=allocate(1000000,entries());
  for(const years of ['',null,9,51,10.5,Infinity]) assert.throws(()=>project(a,projection({years})));
  for(const key of ['usdAnnualReturn','twdAnnualReturn','cashAnnualReturn']){
    for(const value of ['',null,NaN,Infinity,-101,101]) assert.throws(()=>project(a,projection({[key]:value})));
  }
  for(const fxReturn of ['',null,-101,301]) assert.throws(()=>project(a,projection({fxReturn})));
  assert.throws(()=>project(a,projection({years:50,usdAnnualReturn:100})),/範圍/);
});
