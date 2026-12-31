const fs = require('node:fs');
const path = require('node:path');
const assert = require('node:assert/strict');
const root = path.resolve(__dirname, '../..');
const read = name => JSON.parse(fs.readFileSync(path.join(root, 'samples', name), 'utf8'));
const allocation = read('country-allocation-example.json');
const documents = ['us-tw','cn-in','vn-id'].map(x=>read(`country-example-${x}.json`));
const order = ['USA','TWN','IND','CHN','VNM','IDN'];
const countries = order.map(code=>documents.flatMap(x=>x.countries).find(x=>x.code===code));
assert.equal(documents.flatMap(x=>x.countries).length,6);
const sources = documents.flatMap(x=>x.sources).map(s=>({...s,asOfDate:s.asOfDate ?? s.dataAsOf ?? null}));
const sourceMap = new Map(sources.map(s=>[s.id,s]));
assert.equal(sourceMap.size,sources.length,'Duplicate source identity');
function validateSourceReferences(value){
  if(!value || typeof value!=='object') return;
  if(Object.hasOwn(value,'sourceIds')){
    assert.ok(Array.isArray(value.sourceIds) && value.sourceIds.length>0);
    for(const id of value.sourceIds) assert.ok(sourceMap.has(id),`Unknown source ${id}`);
  }
  for(const nested of Object.values(value)) validateSourceReferences(nested);
}
for(const s of sources){
  assert.match(s.id,/^[A-Za-z0-9_-]+$/);
  const u=new URL(s.url);assert.equal(u.protocol,'https:');assert.equal(u.username,'');assert.equal(u.password,'');
  assert.equal(typeof s.title,'string');assert.equal(typeof s.note,'string');
}
for(const c of countries){
  assert.ok(c);assert.equal(c.questions.length,8);
  validateSourceReferences(c);
  assert.deepEqual([...new Set(c.questions.map(q=>q.id))].sort(),['Q1','Q2','Q3','Q4','Q5','Q6','Q7','Q8']);
  for(const q of c.questions){
    for(const key of ['title','answer','strength','weakness','counterEvidence','allocationImplication']) assert.ok(typeof q[key]==='string' && q[key].trim(),`${c.code}/${q.id}/${key}`);
    assert.ok(q.sourceIds.length>0);for(const id of q.sourceIds) assert.ok(sourceMap.has(id),`Unknown source ${id}`);
  }
  const entry=allocation.entries.find(x=>x.id===c.code);
  assert.equal(c.proposedInstrument.quoteCurrency,entry.quoteCurrency);
  const toolUrl=new URL(c.proposedInstrument.url);assert.equal(toolUrl.protocol,'https:');
}
const calc = require('../../RoceTool.Web/wwwroot/country-example/calculator.js');
const initial = calc.allocate(allocation.profile.budgetTwd,allocation.entries);
assert.equal(initial.totalAmount,1000000);
const escape = v=>String(v??'').replace(/[&<>"']/g,c=>({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}[c]));
const e=escape;
const numberTone=(value,places=2)=>Number(value.toFixed(places))<0?'negative':Number(value.toFixed(places))>0?'positive':'neutral';
const numberText=(text,kind='rate',value=null,places=2)=>`<span class="numeric numeric-${kind}"${value===null?'':` data-tone="${numberTone(value,places)}"`}>${e(text)}</span>`;
const links=ids=>[...new Set(ids)].map(id=>`<a href="#source-${e(id)}">${e(sourceMap.get(id).title)} ↗</a>`).join('');
const list=a=>`<ul>${a.map(x=>`<li>${e(x)}</li>`).join('')}</ul>`;
const date=v=>v||'未知';
function country(c){
  const entry=allocation.entries.find(x=>x.id===c.code);
  const v=c.valuation;
  return `<article id="country-${c.code}" class="country-section" data-country="${c.code}">
  <div class="country-intro"><h3>${e(c.name)} <small class="pill">起始示例 ${numberText(`${entry.weight}%`)}</small></h3><p>${e(c.summary)}</p>
  <div class="dual"><div><h4>具體優勢</h4>${list(c.strengths)}</div><div><h4>具體劣勢與限制</h4>${list(c.weaknesses)}</div></div></div>
  <div class="question-list">${c.questions.map(q=>`<details class="question" data-question="${q.id}"><summary><span class="q-number">${q.id}</span><span class="q-label"><strong>${e(q.title)}</strong><small>${e(q.answer)}</small></span><span class="q-toggle" aria-hidden="true"></span></summary><div class="question-body"><div class="q-evidence"><div><h4>支持的優勢</h4><p>${e(q.strength)}</p></div><div><h4>反對證據與限制</h4><p>${e(q.weakness)}</p></div></div><h4>什麼情況會改變判斷</h4><p>${e(q.counterEvidence)}</p><h4>對配置的意義（研究推論）</h4><p>${e(q.allocationImplication)}</p><div class="source-links">${links(q.sourceIds)}</div></div></details>`).join('')}</div>
  ${v?`<div class="valuation"><strong>${e(v.indexName||'指數／工具估值參考')} · ${e(date(v.asOfDate))}</strong><p>${v.priceEarnings!=null?`P/E ${numberText(v.priceEarnings)}；`:''}${v.forwardPriceEarnings!=null?`Forward P/E ${numberText(v.forwardPriceEarnings)}；`:''}${v.priceBook!=null?`P/B ${numberText(v.priceBook)}；`:''}${v.dividendYieldPercent!=null?`指數股息率 ${numberText(`${v.dividendYieldPercent}%`)}`:''}</p><p>${e(v.basis||v.note||'資料方法、日期及市場範圍以原來源為準；不直接當工具實領收益。')}</p>${v.sourceIds?`<div class="source-links">${links(v.sourceIds)}</div>`:''}</div>`:''}
  <div class="instrument"><strong>工具示例：<a href="${e(c.proposedInstrument.url)}" target="_blank" rel="noopener noreferrer">${e(c.proposedInstrument.code)} · ${e(c.proposedInstrument.name)} ↗</a></strong><p>掛牌幣別 ${e(c.proposedInstrument.quoteCurrency)}；${e(c.proposedInstrument.benchmark||'基準見官方文件')}。</p><p>${e(c.proposedInstrument.note)}</p></div>
  <details class="instrument"><summary>重新檢視的條件</summary>${list(c.reviewTriggers)}</details></article>`;
}
const colors=['#3268b2','#258a79','#8f64b3','#c5863b','#b8657d','#778494','#b6c0cb'];
const projectionDefaults={years:10,usdAnnualReturn:0,twdAnnualReturn:0,cashAnnualReturn:0};
const projectionScenarios=[-10,0,10].map(fxReturn=>({fxReturn,...calc.project(initial,{...projectionDefaults,fxReturn})}));
const formattedMoney=n=>`${Math.round(n).toLocaleString('en-US')} 元`;
const formattedPercent=n=>`${numberTone(n)==='negative'?'−':numberTone(n)==='positive'?'+':''}${Math.abs(n).toFixed(2)}%`;
const longTermSection=`<section id="long-term" class="section"><div class="section-head"><div><span class="eyebrow">04 / HOLDING PERIOD & CURRENCY</span><h2>長期持有，匯率也要一起算</h2></div><span class="pill">累計變動 ±10% · 可比較情境</span></div>
<div class="panel"><p>同一筆投資，最後換回新臺幣時，匯率會放大或抵銷成果。以下把美元兌臺幣在整段期間累計跌10%、持平、漲10%並列；不是每年都升貶10%。</p>
<p class="hint">初始股票與現金年化報酬均設${numberText('0%','change',0)}，只觀察匯率；可自行輸入含息再投入的年化總報酬假設，這些數字不是工具的預測報酬。</p>
<div class="number-key" aria-label="數字顏色說明"><span class="numeric numeric-amount">金額</span><span class="numeric numeric-rate">配置比例</span><span class="numeric numeric-fx">匯率標示</span><span class="numeric" data-tone="positive">＋增加</span><span class="numeric" data-tone="negative">−減少</span><span class="numeric" data-tone="neutral">0 持平</span></div>
<div class="projection-controls"><label class="field" for="holding-years">持有年數（10–50年）<input id="holding-years" type="number" min="10" max="50" step="1" value="10"></label><label class="field" for="long-usd-return">境外工具美元年化總報酬（%）<input id="long-usd-return" type="number" min="-100" max="100" step="0.1" value="0"></label><label class="field" for="long-twd-return">臺幣股票工具年化總報酬（%）<input id="long-twd-return" type="number" min="-100" max="100" step="0.1" value="0"></label><label class="field" for="long-cash-return">臺幣現金年化報酬（%）<input id="long-cash-return" type="number" min="-100" max="100" step="0.1" value="0"></label></div>
<div id="projection-error" role="alert" class="error" hidden></div><div id="projection-output" role="status" aria-live="polite"><div class="projection-grid">${projectionScenarios.map(r=>`<article class="projection-card" data-projection="${r.fxReturn}"><h3 class="fx-heading">美元兌臺幣 ${numberText(r.fxReturn<0?'−10%':r.fxReturn>0?'+10%':'持平','change',r.fxReturn)}</h3><p class="hint scenario-description">整段累計 · 等效年化 <span class="numeric" data-tone="${numberTone(r.fxAnnualizedPercent)}" data-projection-field="fx-annual">${formattedPercent(r.fxAnnualizedPercent)}</span></p><span class="hint">期末臺幣總資產</span><strong class="projection-value numeric numeric-amount" data-projection-field="end">${formattedMoney(r.endValue)}</strong><dl><div><dt>相對匯率持平的差額</dt><dd class="numeric" data-tone="${numberTone(r.fxImpact,0)}" data-projection-field="fx">${r.fxImpact<0?'−':r.fxImpact>0?'+':''}${formattedMoney(Math.abs(r.fxImpact))}</dd></div><div><dt>組合累積報酬</dt><dd class="numeric" data-tone="${numberTone(r.returnPercent)}" data-projection-field="total">${formattedPercent(r.returnPercent)}</dd></div><div><dt>組合等效年化報酬</dt><dd class="numeric" data-tone="${numberTone(r.annualizedPercent)}" data-projection-field="annual">${formattedPercent(r.annualizedPercent)}</dd></div></dl></article>`).join('')}</div><p class="hint number-note" id="projection-bridge">以${numberText('100萬元','amount')}目前配置，股票及現金報酬${numberText('0%','change',0)}時，美元工具換算帶來${numberText('±45,000元','fx')}的差異。</p></div>
<details class="instrument"><summary>長期計算方式與適用邊界</summary><p>美元工具期末臺幣金額＝起始臺幣預算×（1＋美元年化總報酬）<sup>年數</sup>×（1＋整段USD/TWD累計變動）。匯率等效年化＝（1＋累計匯率變動）<sup>1／年數</sup>−1；僅方便比較，不代表每年走勢如此。</p><p>臺幣股票及現金各按自己的年化假設複利，不再乘USD/TWD。美元ETF總報酬已含底層市場及當地匯率影響，不重乘人民幣、盧比等；美元掛牌工具預算也不代表完整底層美元曝險。</p><p>一次投入後持有、含息再投入、無追加／提領或再平衡；年化假設以已反映基金內部費用的總報酬理解，未計個人交易、換匯成本、稅費與通膨，未使用歷史匯率回測。</p></details>
<p class="limitations">±10%是比較情境，不是匯率預測、歷史常態或上下限。期末金額不能看出中途最大跌幅，仍須另看上方壓力檢查；顯示金額各自四捨五入到元，差額可能有1元誤差。匯率概念參考：<a href="https://www.investor.gov/introduction-investing/investing-basics/investment-products/international-investing" target="_blank" rel="noopener noreferrer">Investor.gov 國際投資說明 ↗</a>。</p></div></section>`;
const html=`<!doctype html><html lang="zh-Hant"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>國運八問與100萬元配置示例 · ROCE觀察站</title><link rel="stylesheet" href="country-example/style.css"></head><body>
<header><div class="header-inner"><a class="brand" href="/Philosophy?domain=country"><b>R</b><span>ROCE 觀察站<small>COUNTRY RESEARCH EXAMPLE</small></span></a><nav aria-label="返回網站"><a href="/Philosophy?domain=country">哲學與策略</a><a href="/Finance/Banks">銀行分析</a></nav></div></header>
<main><section class="hero"><div><span class="eyebrow">COUNTRY RESEARCH · EXAMPLE / 2026.10.22</span><h1>把國運，變成<br>有理由的配置。</h1><p class="lead">六個國家，同一套八問。先看優勢、劣勢與反證，再回答這${numberText('100萬元','amount')}為什麼這樣分。</p><p class="hint">這是可操作的研究設計示例，尚非正式多國歷年資料平台。來源日期、推論與配置假設分開呈現。</p></div><aside class="hero-note"><span class="eyebrow">YOUR CONFIRMED EXAMPLE</span><h2>${numberText('NT$ 1,000,000','amount')}</h2><div class="profile-grid"><div>投資期間<strong>${numberText('10 年以上','rate')}</strong></div><div>暫時跌幅承受<strong>${numberText('約 30%','risk')}</strong></div><div>緊急預備金<strong>已另留</strong></div><div>其他既有持倉<strong>示例假設為無</strong></div></div><p>30%是承受條件，不是能保證的最大跌幅；現金部位屬投資組合防守，與預備金分開。</p></aside></section>
<nav class="section-links" aria-label="本頁區塊"><a href="#research">01 六國八問</a><a href="#allocation">02 配置與理由</a><a href="#stress">03 下跌壓力</a><a href="#long-term">04 長期與匯率</a><a href="#sources">05 原始證據</a></nav>
<section id="research" class="section"><div class="section-head"><div><span class="eyebrow">01 / ASSESS EACH COUNTRY</span><h2>先回答問題，再決定比例</h2></div><span class="pill">${numberText('6')} 國 · ${numberText('48')} 題 · ${numberText(sources.length)} 個來源</span></div><nav class="country-nav" aria-label="選擇研究國家">${countries.map(c=>`<a href="#country-${c.code}" data-country-link="${c.code}"><strong>${e(c.name)}</strong><small>${numberText(`${allocation.entries.find(x=>x.id===c.code).weight}%`)} 起始示例</small></a>`).join('')}</nav><div id="country-panels">${countries.map(country).join('')}</div></section>
<section id="allocation" class="section"><div class="section-head"><div><span class="eyebrow">02 / ALLOCATION & REASONS</span><h2>每一筆，都有支持與限制</h2></div><span class="pill">起始情境 · 不是最佳化權重</span></div><div class="panel"><div class="allocation-controls"><label class="field" for="budget">可投資金額（新臺幣整數）<input class="budget-input" id="budget" type="number" min="1" max="1000000000" step="1" value="1000000"></label><button type="button" class="button primary" id="reset-example">還原起始示例</button><span class="hint">修改只影響此頁，未保存或下單。</span></div><div id="allocation-error" class="error" role="alert" hidden></div>
<div class="allocation-table-wrap" tabindex="0" role="region" aria-label="資金配置與理由，可橫向捲動"><table class="allocation-table"><thead><tr><th scope="col">研究對象／工具示例</th><th scope="col">可調比例（%）</th><th scope="col">新臺幣金額</th><th scope="col">為什麼配置，為什麼不更多</th></tr></thead><tbody>${allocation.entries.map(x=>{const c=countries.find(c=>c.code===x.id);return `<tr><th scope="row">${e(x.name)}<small>${c?`${e(c.proposedInstrument.code)} · ${e(x.quoteCurrency)}`:'TWD · 名目現金'}</small></th><td><label class="sr-only" for="weight-${x.id}">${e(x.name)}配置比例</label><input id="weight-${x.id}" data-weight="${x.id}" type="number" min="0" max="100" step="0.01" value="${x.weight}"></td><td class="amount" data-amount="${x.id}">${(x.weight*10000).toLocaleString('en-US')} 元</td><td class="reason">${e(x.reason)}<details><summary>限制比例與重新檢視條件</summary><p><strong>為什麼不更多：</strong>${e(x.limitReason)}</p><p><strong>何時重看：</strong>${e(x.review)}</p>${c?`<a href="#country-${x.id}" data-country-link="${x.id}">回到${e(c.name)}八問 →</a>`:''}</details></td></tr>`}).join('')}</tbody></table></div>
<div id="allocation-output"><div class="allocation-total"><span>合計 <strong class="numeric numeric-rate" id="weight-total">100%</strong></span><span>新臺幣 <strong class="numeric numeric-amount" id="amount-total">1,000,000 元</strong></span></div><div class="bars" aria-hidden="true">${allocation.entries.map((x,i)=>`<span data-bar="${x.id}" style="width:${x.weight}%;background:${colors[i]}"></span>`).join('')}</div><div class="legend">${allocation.entries.map((x,i)=>`<span><i class="dot" style="background:${colors[i]}"></i>${e(x.name)} <b class="numeric numeric-rate" data-legend="${x.id}">${x.weight}%</b></span>`).join('')}</div><p class="hint" id="budget-split">股票${numberText('55%')} · 臺幣現金${numberText('45%')} · 美元掛牌工具預算${numberText('45%','fx')}</p></div>
<p id="allocation-warnings" class="constraint-note" hidden></p><details class="instrument"><summary>起始比例如何形成</summary><ol class="method-list">${allocation.method.map(x=>`<li>${e(x)}</li>`).join('')}</ol></details><p class="limitations">此表為工具預算，不是已完成逐檔持股穿透的經濟／幣別曝險；各工具仍可能有跨國營收、間接曝險及現金。此版未估出各國最適區間。交易單位、換匯、稅費、價差及券商可用性尚未納入下單計算。</p></div></section>
<section id="stress" class="section"><div class="section-head"><div><span class="eyebrow">03 / TEST THE ASSUMPTIONS</span><h2>${numberText('30%','risk')}承受條件，怎麼檢查？</h2></div><span class="pill">共同假設 · 非歷史回測或預測</span></div><div class="panel">
<div class="stress-controls"><label class="field" for="usd-return">境外ETF美元價格變動（%）<input id="usd-return" type="number" min="-100" max="300" step="1" value="-50"></label><label class="field" for="twd-return">臺幣股票工具價格變動（%）<input id="twd-return" type="number" min="-100" max="300" step="1" value="-50"></label><label class="field" for="fx-return">美元兌臺幣變動（%）<input id="fx-return" type="number" min="-100" max="300" step="1" value="-10"></label></div>
<div class="stress-presets">${[-40,-50,-60].map(value=>`<button type="button" class="button" data-preset="${value}">股價${numberText(`−${Math.abs(value)}%`,'change',value)}／美元${numberText('−10%','change',-10)}</button>`).join('')}</div>
<div id="stress-error" role="alert" class="error" hidden></div><div class="stress-result" id="stress-result" role="status" aria-live="polite"><div>情境後資產<strong class="numeric numeric-amount" id="stress-after">702,500 元</strong><small>未計稅費、利息或現金購買力變化</small></div><div>損益金額<strong class="numeric" data-tone="negative" id="stress-change">−297,500 元</strong><small>依目前預算與比例</small></div><div>組合變動<strong class="numeric" data-tone="negative" id="stress-percent">−29.75%</strong><small>不是可保證的最大跌幅</small></div></div><p class="stress-message" id="stress-message"></p>
<details class="instrument"><summary>匯率公式與邊界</summary><p>境外工具臺幣報酬 =（1＋工具美元報酬）×（1＋美元兌臺幣變動）−1。輸入ETF美元價格變動時，底層市場與匯率影響已在其中，不再另乘人民幣、印度盧比等變化。</p><p>臺幣工具只套臺幣價格變動；臺幣現金本例假設名目不變。各項變動採同一假想期間，不是將不同時點歷史最大跌幅相加。</p></details></div></section>
${longTermSection}
<section id="sources" class="section"><div class="section-head"><div><span class="eyebrow">05 / CHECK THE EVIDENCE</span><h2>來源、日期與限制</h2></div><span class="pill">人工查核快照 · 2026-10-22</span></div><p class="hint">八問結論與配置是研究推論；官方來源並未建議本頁各國權重。歷史值、估計、預測及不同指數範圍以逐筆註記為準。</p><div class="source-list">${sources.map(s=>`<article class="source-item" id="source-${e(s.id)}"><a href="${e(s.url)}" target="_blank" rel="noopener noreferrer">${e(s.title)} ↗</a><p>資料截至／版本：${e(date(s.asOfDate))}；公布：${e(date(s.publishedOn))}</p><p>${e(s.note)}</p>${s.verificationStatus?`<p>查核方式：${e(s.verificationStatus)}</p>`:''}</article>`).join('')}</div><p class="limitations">本示例已提供六國八問與可調配置；尚未完成正式六國歷年數據庫、完整持股穿透、個人研究保存、可交易單位／稅費試算、自動資料更新及真實個人條件適配。</p></section>
<noscript><p class="error">JavaScript未啟用：可閱讀全部六國研究、來源及起始配置；調整比例與壓力試算需啟用JavaScript。</p></noscript></main><footer>ROCE 觀察站 · 國運研究與配置設計示例 · 不執行交易，不保證回撤或報酬。</footer><script defer src="country-example/data.js"></script><script defer src="country-example/calculator.js"></script><script defer src="country-example/app.js"></script></body></html>`;
const output = path.join(root,'RoceTool.Web/wwwroot');
// Controls stay inert if JavaScript is unavailable; the static research remains readable.
const enhancedHtml=html.replace(/<(input|button)\b([^>]*)>/g,(tag,name,attributes)=>{
  if(name==='button') return `<button data-requires-js disabled${attributes}>`;
  const id=attributes.match(/\bid="([^"]+)"/)[1];
  const kind=id==='budget'?'amount':id==='holding-years'||id.startsWith('weight-')?'rate':id==='fx-return'?'fx':'change';
  const value=Number(attributes.match(/\bvalue="([^"]+)"/)[1]);
  const state=kind==='change'||kind==='fx'?` data-tone="${numberTone(value)}"`:'';
  return `<input data-requires-js disabled data-number-kind="${kind}"${state}${attributes}>`;
});
fs.writeFileSync(path.join(output,'country-example.html'),enhancedHtml,'utf8');
fs.writeFileSync(path.join(output,'country-example/data.js'),`globalThis.COUNTRY_EXAMPLE_DATA = ${JSON.stringify({allocation,countries,sources})};\n`,'utf8');
const md=['# 六國八問與100萬元配置示例','', `研究查核日期：2026-10-22。使用者確認情境：新臺幣100萬元、10年以上、緊急預備金另留、可接受約30%暫時跌幅。這是研究與功能設計示例。${allocation.profile.existingHoldingsAssumption}`,'', '## 起始配置與理由','', '| 研究對象 | 比例 | 新臺幣金額 | 工具示例 | 理由與限制 |','|---|---:|---:|---|---|',...allocation.entries.map(x=>`| ${x.name} | ${x.weight}% | ${(x.weight*10000).toLocaleString('en-US')} | ${countries.find(c=>c.code===x.id)?.proposedInstrument.code||'TWD現金'} | ${x.reason} ${x.limitReason} |`),'', ...allocation.method.map(x=>`- ${x}`),'', '壓力結果未計交易成本、稅費、利息或現金購買力變化。','', '## 六國完整八問',''];
for(const c of countries){
 md.push(`### ${c.name}`, '', c.summary, '',`優勢：${c.strengths.join('；')}`, '',`劣勢：${c.weaknesses.join('；')}`,'');
 for(const q of c.questions) md.push(`#### ${q.id} ${q.title}`,'',q.answer,'',`- 優勢：${q.strength}`,`- 限制：${q.weakness}`,`- 改變判斷的條件：${q.counterEvidence}`,`- 對配置的意義：${q.allocationImplication}`,`- 來源：${q.sourceIds.map(id=>`[${sourceMap.get(id).title}](${sourceMap.get(id).url})`).join('、')}`,'');
 if(c.valuation) md.push(`估值方法與範圍：${c.valuation.basis||c.valuation.note||'以官方文件為準。'}`,'');
 md.push(`工具示例：[${c.proposedInstrument.code} ${c.proposedInstrument.name}](${c.proposedInstrument.url})。${c.proposedInstrument.note}`,'');
}
md.push('## 10年持有與匯率情境','', '以下將股票及現金年化總報酬先設0%，單獨觀察匯率。USD/TWD變動是整段10年累計，不是每年變動10%；±10%為比較情境，不是預測、歷史常態或上下限。','', '| 10年USD/TWD累計變動 | 等效年化匯率 | 期末臺幣資產 | 相對匯率持平差額 |','|---|---:|---:|---:|',...projectionScenarios.map(r=>`| ${r.fxReturn}% | ${formattedPercent(r.fxAnnualizedPercent)} | ${formattedMoney(r.endValue)} | ${r.fxImpact<0?'−':r.fxImpact>0?'+':''}${formattedMoney(Math.abs(r.fxImpact))} |`),'', '美元工具期末臺幣金額＝起始臺幣預算×（1＋工具美元年化總報酬）^年數×（1＋整段USD/TWD累計變動）。工具總報酬含息再投入且已反映基金內部費用，當地市場與貨幣影響已在美元報酬中，不再重乘底層貨幣；臺幣股票及現金按自己的年化假設複利。','', '頁面可調10–50年與三類年化報酬；一次投入後持有，沒有追加、提領或再平衡，未計個人交易／換匯成本、稅費與通膨。匯率影響作用於成長後的美元資產；期末金額無法判定中途最大跌幅，不能替代30%承受條件的壓力檢查。','', '匯率概念參考：[Investor.gov 國際投資說明](https://www.investor.gov/introduction-investing/investing-basics/investment-products/international-investing)，不作為本頁±10%或年化報酬的預測依據。','');
md.push('## 來源與證據界線','',...sources.map(s=>`- [${s.title}](${s.url})；資料期／版本：${date(s.asOfDate)}；公布日：${date(s.publishedOn)}。${s.note}`),'','## 未完成範圍','','正式多國歷年資料、完整持股穿透、個人研究保存、交易單位與稅費、持續自動更新及個人化適配未完成。此版可操作頁面為國運研究與配置設計示例。','');
fs.writeFileSync(path.join(root,'docs/country-allocation-example-20261022.md'),md.join('\n'),'utf8');
console.log(JSON.stringify({countries:countries.length,questions:countries.reduce((n,c)=>n+c.questions.length,0),sources:sources.length,budget:initial.totalAmount,generated:['country-example.html','country-example/data.js','docs/country-allocation-example-20261022.md']}));
