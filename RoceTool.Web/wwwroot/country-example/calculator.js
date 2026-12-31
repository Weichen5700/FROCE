(function (root) {
  'use strict';
  function number(value, label) {
    if (value === null || value === undefined || String(value).trim() === '' || !Number.isFinite(Number(value))) {
      throw new Error(`${label}請填入有效數字。`);
    }
    return Number(value);
  }
  function percent(value, label) {
    const n = number(value, label);
    if (n < 0 || n > 100 || Math.abs(n * 100 - Math.round(n * 100)) > 0.000001) {
      throw new Error(`${label}須介於0–100%，最多兩位小數。`);
    }
    return Math.round(n * 100);
  }
  function allocate(budgetValue, entries) {
    const budget = number(budgetValue, '預算');
    if (!Number.isSafeInteger(budget) || budget <= 0 || budget > 1000000000) throw new Error('預算須為1至10億元的新臺幣整數。');
    if (!Array.isArray(entries) || entries.length === 0 || new Set(entries.map(x => x.id)).size !== entries.length) throw new Error('配置項目缺漏或重複。');
    const positions = entries.map(x => {
      if (!['TWD', 'USD'].includes(x.quoteCurrency) || !x.id || x.id === 'CASH' && x.quoteCurrency !== 'TWD') throw new Error('配置項目或計價幣別無效。');
      return { ...x, points: percent(x.weight, x.id) };
    });
    const total = positions.reduce((sum, x) => sum + x.points, 0);
    if (total !== 10000) throw new Error(`比例合計為${(total / 100).toFixed(2)}%，請調整至100%；未自動更改你的比例。`);
    const amounts = positions.map((x, i) => ({ i, amount: Math.floor(budget * x.points / 10000), remainder: budget * x.points % 10000 }));
    let unused = budget - amounts.reduce((sum, x) => sum + x.amount, 0);
    const order = [...amounts].sort((a, b) => b.remainder - a.remainder || a.i - b.i);
    for (let i = 0; i < unused; i++) order[i].amount++;
    const result = positions.map((x, i) => ({ ...x, weight: x.points / 100, amount: amounts[i].amount }));
    return { budget, positions: result, totalWeight: 100, totalAmount: result.reduce((sum, x) => sum + x.amount, 0) };
  }
  function shock(value, label) {
    const n = number(value, label);
    if (n < -100 || n > 300) throw new Error(`${label}須介於−100%至300%。`);
    return n / 100;
  }
  function stress(allocation, assumptions) {
    const usd = shock(assumptions.usdReturn, '境外工具美元價格變動');
    const twd = shock(assumptions.twdReturn, '臺幣股票工具價格變動');
    const fx = shock(assumptions.fxReturn, '美元兌新臺幣變動');
    let endValue = 0;
    const rows = allocation.positions.map(x => {
      const factor = x.id === 'CASH' ? 1 : x.quoteCurrency === 'USD' ? (1 + usd) * (1 + fx) : (1 + twd);
      const after = x.amount * factor;
      endValue += after;
      return { id: x.id, before: x.amount, after, change: after - x.amount };
    });
    return { endValue, change: endValue - allocation.budget, returnPercent: (endValue / allocation.budget - 1) * 100, rows };
  }
  function annualRate(value, label) {
    const n = number(value, label);
    if (n < -100 || n > 100) throw new Error(`${label}須介於−100%至100%。`);
    return n / 100;
  }
  function project(allocation, assumptions) {
    const years = number(assumptions.years, '持有年數');
    if (!Number.isInteger(years) || years < 10 || years > 50) throw new Error('持有年數須為10至50年的整數。');
    const usd = annualRate(assumptions.usdAnnualReturn, '境外工具美元年化總報酬');
    const twd = annualRate(assumptions.twdAnnualReturn, '臺幣股票工具年化總報酬');
    const cash = annualRate(assumptions.cashAnnualReturn, '臺幣現金年化報酬');
    const fx = shock(assumptions.fxReturn, '整段期間美元兌臺幣變動');
    let endValue = 0, marketGain = 0, cashGain = 0, fxImpact = 0;
    const rows = allocation.positions.map(x => {
      const rate = x.id === 'CASH' ? cash : x.quoteCurrency === 'USD' ? usd : twd;
      const beforeFx = x.amount * Math.pow(1 + rate, years);
      // Annual total return already includes underlying-market currency effects.
      // USD/TWD is the final conversion and is applied once over the full period.
      const conversion = x.quoteCurrency === 'USD' ? beforeFx * fx : 0;
      const after = beforeFx + conversion;
      if (!Number.isFinite(beforeFx) || beforeFx > Number.MAX_SAFE_INTEGER || !Number.isFinite(after) || after > Number.MAX_SAFE_INTEGER) {
        throw new Error('試算金額超過可安全顯示範圍，請降低期間或報酬假設。');
      }
      if (x.id === 'CASH') cashGain += beforeFx - x.amount;
      else marketGain += beforeFx - x.amount;
      fxImpact += conversion;endValue += after;
      return { id:x.id, before:x.amount, beforeFx, fxImpact:conversion, after };
    });
    if (!Number.isFinite(endValue) || endValue > Number.MAX_SAFE_INTEGER) throw new Error('試算金額超過可安全顯示範圍，請降低期間或報酬假設。');
    return {
      years, endValue, change:endValue-allocation.budget,
      returnPercent:(endValue/allocation.budget-1)*100,
      annualizedPercent:(Math.pow(endValue/allocation.budget,1/years)-1)*100,
      fxAnnualizedPercent:(Math.pow(1+fx,1/years)-1)*100,
      marketGain, cashGain, fxImpact, rows
    };
  }
  function checks(allocation) {
    const equityPoints = allocation.positions.filter(x => x.id !== 'CASH').reduce((sum, x) => sum + x.points, 0);
    const usdPoints = allocation.positions.filter(x => x.quoteCurrency === 'USD').reduce((sum, x) => sum + x.points, 0);
    const satellitePoints = allocation.positions.filter(x => ['IND','CHN','VNM','IDN'].includes(x.id)).reduce((sum, x) => sum + x.points, 0);
    const warnings = [];
    if (equityPoints > 5500) warnings.push('股票比例超過此示例55%的起始風險預算。');
    if (usdPoints > 4500) warnings.push('美元掛牌工具的預算超過此示例45%的起始比例；此數不是底層實際幣別曝險。');
    if (satellitePoints > 1500) warnings.push('四個成長／待研究市場合計超過此示例15%的起始比例。');
    if (allocation.positions.some(x => x.id !== 'CASH' && x.points > 3000)) warnings.push('單一國家工具預算超過此示例30%的集中度檢查門檻。');
    if (allocation.positions.some(x => x.id === 'IDN' && x.weight > 0)) warnings.push('印尼仍有市場分類與可投資性待查事項；增加比例需重新核對Q5、Q7與Q8。');
    return { equity: equityPoints / 100, cash: (10000 - equityPoints) / 100, usdBudget: usdPoints / 100, satellite: satellitePoints / 100, warnings };
  }
  const api = Object.freeze({ allocate, stress, project, checks });
  if (typeof module !== 'undefined' && module.exports) module.exports = api;
  else root.CountryExampleCalculator = api;
})(typeof globalThis !== 'undefined' ? globalThis : this);
