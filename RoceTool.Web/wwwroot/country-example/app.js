(function () {
  'use strict';
  const data = globalThis.COUNTRY_EXAMPLE_DATA;
  const calculator = globalThis.CountryExampleCalculator;
  const byId = id => document.getElementById(id);
  const allocationError = byId('allocation-error');
  if (!data || !calculator || typeof calculator.project !== 'function') {
    allocationError.hidden = false;
    allocationError.textContent = '互動計算檔未完整載入，以下保留起始示例及研究內容；請重新載入頁面。';
    return;
  }
  const money = n => `${new Intl.NumberFormat('zh-TW',{maximumFractionDigits:0}).format(n)} 元`;
  const tone = (n,digits=2) => Number(n.toFixed(digits)) < 0 ? 'negative' : Number(n.toFixed(digits)) > 0 ? 'positive' : 'neutral';
  const sign = (n,digits) => tone(n,digits)==='negative' ? '−' : tone(n,digits)==='positive' ? '+' : '';
  const signed = n => `${sign(n,0)}${new Intl.NumberFormat('zh-TW',{maximumFractionDigits:0}).format(Math.abs(n))} 元`;
  const percent = n => `${sign(n,2)}${Math.abs(n).toFixed(2)}%`;
  function paintNumber(node,text,value=null,digits=2) {
    node.textContent=text;node.classList.add('numeric');
    if(value===null) delete node.dataset.tone;
    else node.dataset.tone=tone(value,digits);
  }
  function inlineNumbers(node,parts) {
    node.replaceChildren(...parts.map(part=>{
      if(typeof part==='string') return document.createTextNode(part);
      const span=document.createElement('span');span.className=`numeric numeric-${part.kind}`;
      paintNumber(span,part.text,part.value??null,part.digits??2);return span;
    }));
  }
  function tintInputs(ids) {
    for(const id of ids){
      const input=byId(id),n=Number(input.value);
      input.dataset.tone=input.value.trim()==='' || !Number.isFinite(n) || n<Number(input.min) || n>Number(input.max) ? 'neutral' : tone(n,2);
    }
  }
  let currentAllocation = null;
  const budget = byId('budget');
  const weights = data.allocation.entries.map(entry => ({entry,input:byId(`weight-${entry.id}`)}));
  const output = byId('allocation-output');
  const stressOutput = byId('stress-result');
  const stressError = byId('stress-error');
  const warnings = byId('allocation-warnings');
  const mode = document.createElement('p');
  mode.className = 'hint';mode.id='allocation-mode';output.before(mode);
  const projectionFields=['holding-years','long-usd-return','long-twd-return','long-cash-return'];

  function renderProjection() {
    tintInputs(['long-usd-return','long-twd-return','long-cash-return']);
    const result=byId('projection-output');
    const error=byId('projection-error');
    error.hidden=true;
    if (!currentAllocation) {
      result.hidden=true;error.hidden=false;error.textContent='請先完成合計100%的有效配置，再比較長期匯率影響。';return;
    }
    try {
      const assumptions={years:byId('holding-years').value,usdAnnualReturn:byId('long-usd-return').value,twdAnnualReturn:byId('long-twd-return').value,cashAnnualReturn:byId('long-cash-return').value};
      // Finish all scenarios before showing any result, so a failed scenario cannot leave mixed outputs.
      const scenarios=[-10,0,10].map(fxReturn=>({fxReturn,...calculator.project(currentAllocation,{...assumptions,fxReturn})}));
      for(const r of scenarios){
        const card=document.querySelector(`[data-projection="${r.fxReturn}"]`);
        for(const [field,text,value,digits] of [
          ['fx-annual',percent(r.fxAnnualizedPercent),r.fxAnnualizedPercent,2],
          ['end',money(r.endValue),null,0],['fx',signed(r.fxImpact),r.fxImpact,0],
          ['total',percent(r.returnPercent),r.returnPercent,2],['annual',percent(r.annualizedPercent),r.annualizedPercent,2]
        ]) {
          paintNumber(card.querySelector(`[data-projection-field="${field}"]`),text,value,digits);
        }
      }
      const base=scenarios[1];
      inlineNumbers(byId('projection-bridge'),[
        '持有',{text:`${base.years}年`,kind:'rate'},'；匯率持平時，股票工具成長',
        {text:signed(base.marketGain),kind:'change',value:base.marketGain,digits:0},'、現金成長',
        {text:signed(base.cashGain),kind:'change',value:base.cashGain,digits:0},
        '。各卡差額作用於成長後的美元工具，沒有把',{text:'10%',kind:'fx'},'當成年率。這是順序算術拆解，非績效歸因。'
      ]);
      result.hidden=false;
    } catch(errorValue) {
      result.hidden=true;error.hidden=false;error.textContent=errorValue.message;
    }
  }

  function renderStress() {
    tintInputs(['usd-return','twd-return','fx-return']);
    stressError.hidden=true;
    if (!currentAllocation) { stressOutput.hidden=true;byId('stress-message').textContent='請先完成合計100%的有效配置。';return; }
    try {
      const r=calculator.stress(currentAllocation,{usdReturn:byId('usd-return').value,twdReturn:byId('twd-return').value,fxReturn:byId('fx-return').value});
      const over=r.change < -currentAllocation.budget * 0.30 - 0.000001;
      stressOutput.hidden=false;stressOutput.classList.toggle('is-over',over);
      paintNumber(byId('stress-after'),money(r.endValue));
      paintNumber(byId('stress-change'),signed(r.change),r.change,0);
      paintNumber(byId('stress-percent'),percent(r.returnPercent),r.returnPercent,2);
      byId('stress-message').textContent=over ? '這組假設的損失已超過30%參考條件。可調整比例再檢查；系統不會替你改權重。' : r.returnPercent > 0 ? '這組假設為正報酬，不能代替下跌情境檢查。' : '這組假設未超過30%參考條件；其他衝擊、費用與市場路徑仍可能帶來更大損失。';
    } catch(error) {
      stressOutput.hidden=true;stressError.hidden=false;stressError.textContent=error.message;
      byId('stress-message').textContent='';
    }
  }
  function renderAllocation() {
    allocationError.hidden=true;warnings.hidden=true;warnings.textContent='';
    try {
      currentAllocation=calculator.allocate(budget.value,weights.map(({entry,input})=>({...entry,weight:input.value})));
      for(const p of currentAllocation.positions){
        paintNumber(document.querySelector(`[data-amount="${p.id}"]`),money(p.amount));
        document.querySelector(`[data-bar="${p.id}"]`).style.width=`${p.weight}%`;
        document.querySelector(`[data-legend="${p.id}"]`).textContent=`${p.weight}%`;
      }
      output.hidden=false;
      byId('weight-total').textContent='100%';byId('amount-total').textContent=money(currentAllocation.totalAmount);
      const check=calculator.checks(currentAllocation);
      inlineNumbers(byId('budget-split'),['股票',{text:`${check.equity}%`,kind:'rate'},' · 臺幣現金',{text:`${check.cash}%`,kind:'rate'},' · 美元掛牌工具預算',{text:`${check.usdBudget}%`,kind:'fx'},'（非底層幣別曝險）']);
      if(check.warnings.length){warnings.hidden=false;warnings.textContent=check.warnings.join(' ');}
      const changed=currentAllocation.positions.some(p=>p.weight!==data.allocation.entries.find(x=>x.id===p.id).weight);
      mode.textContent=changed ? '目前已手動改比例。各國研究與配置理由仍對應起始情境，未重新評估你的新權重；請連同風險及來源重新核對。' : '目前使用已說明理由的起始比例；可改金額或比例觀察結果。';
    } catch(error) {
      currentAllocation=null;output.hidden=true;allocationError.hidden=false;allocationError.textContent=error.message;
      for(const node of document.querySelectorAll('[data-amount]')) paintNumber(node,'—',0);
      mode.textContent='配置未完成；金額與壓力結果已隱藏，未沿用先前數字。';
    }
    renderStress();
    renderProjection();
  }
  function selectCountry(code) {
    if(!data.countries.some(c=>c.code===code)) return;
    document.querySelectorAll('.country-section').forEach(el=>{el.hidden=el.dataset.country!==code;});
    document.querySelectorAll('.country-nav [data-country-link]').forEach(el=>{
      if(el.dataset.countryLink===code) el.setAttribute('aria-current','page');else el.removeAttribute('aria-current');
    });
  }
  document.querySelectorAll('[data-country-link]').forEach(link=>link.addEventListener('click',()=>selectCountry(link.dataset.countryLink)));
  window.addEventListener('hashchange',()=>{if(location.hash.startsWith('#country-')) selectCountry(location.hash.slice(9));});
  selectCountry(location.hash.startsWith('#country-') ? location.hash.slice(9) : 'USA');
  budget.addEventListener('input',renderAllocation);
  weights.forEach(({input})=>input.addEventListener('input',renderAllocation));
  ['usd-return','twd-return','fx-return'].forEach(id=>byId(id).addEventListener('input',renderStress));
  projectionFields.forEach(id=>byId(id).addEventListener('input',renderProjection));
  document.querySelectorAll('[data-preset]').forEach(button=>button.addEventListener('click',()=>{
    byId('usd-return').value=button.dataset.preset;byId('twd-return').value=button.dataset.preset;byId('fx-return').value=-10;renderStress();
  }));
  byId('reset-example').addEventListener('click',()=>{
    budget.value=data.allocation.profile.budgetTwd;
    weights.forEach(({entry,input})=>{input.value=entry.weight;});
    byId('usd-return').value=-50;byId('twd-return').value=-50;byId('fx-return').value=-10;
    byId('holding-years').value=10;
    ['long-usd-return','long-twd-return','long-cash-return'].forEach(id=>{byId(id).value=0;});
    renderAllocation();
  });
  document.querySelectorAll('[data-requires-js]').forEach(el=>{el.disabled=false;});
  renderAllocation();
})();
