(() => {
  let activeNavigation = null;
  let renderedPage = window.location.pathname + window.location.search;
  let scanPollTimer = null;
  let scanPollController = null;
  let frameworkChapters = [];
  let chapterScrollFrame = 0;
  const financialRefreshStarted = new Set();
  const mainSelector = "main.shell";
  const topbar = document.querySelector(".topbar");
  const navigationStatus = document.getElementById("page-navigation-status");

  document.addEventListener("click", (event) => {
    if (!(event.target instanceof Element)) return;

    const confirmTarget = event.target.closest("[data-confirm]");
    if (confirmTarget && !window.confirm(confirmTarget.dataset.confirm)) {
      event.preventDefault();
      return;
    }

    const link = event.target.closest("a[href]");
    if (!link || event.defaultPrevented || event.button !== 0 ||
        event.metaKey || event.ctrlKey || event.shiftKey || event.altKey ||
        link.target || link.hasAttribute("download") || link.dataset.noAjax !== undefined) return;

    const destination = new URL(link.href, window.location.href);
    if (destination.origin !== window.location.origin) return;
    if (destination.pathname === window.location.pathname &&
        destination.search === window.location.search && destination.hash) {
      if (destination.hash === window.location.hash && link.closest(".framework-section-links")) {
        event.preventDefault();
        document.getElementById(destination.hash.slice(1))?.scrollIntoView();
      }
      return;
    }

    event.preventDefault();
    navigate(destination.href, { history: "push" });
  });

  document.addEventListener("submit", (event) => {
    const form = event.target;
    if (!(form instanceof HTMLFormElement) || form.dataset.noAjax !== undefined || form.target) return;
    if (form.querySelector('input[type="file"]')) return;

    const method = (form.method || "get").toUpperCase();
    if (method !== "GET" && method !== "POST") return;

    const submitter = event.submitter;
    const action = submitter?.hasAttribute("formaction") ? submitter.formAction : form.action;
    const destination = new URL(action || window.location.href, window.location.href);
    if (destination.origin !== window.location.origin) return;

    event.preventDefault();
    if (method === "GET") {
      const data = new FormData(form);
      if (submitter?.name) data.append(submitter.name, submitter.value);
      destination.search = "";
      for (const [key, value] of data.entries()) {
        if (typeof value === "string") destination.searchParams.append(key, value);
      }
      navigate(destination.href, { history: "push" });
      return;
    }

    const data = new FormData(form);
    if (submitter?.name) data.append(submitter.name, submitter.value);
    navigate(destination.href, { method: "POST", body: data, history: "push" });
  }, true);

  document.addEventListener("input", (event) => {
    if (event.target instanceof HTMLInputElement && event.target.dataset.numberKind === "change")
      updateChangeInput(event.target);
  });

  window.addEventListener("popstate", (event) => {
    // Native same-page anchors also raise popstate; keep the current content and let them scroll.
    if (renderedPage === window.location.pathname + window.location.search && window.location.hash) {
      return;
    }
    navigate(window.location.href, { history: "none", restoreScroll: event.state?.scrollY ?? 0 });
  });

  window.addEventListener("DOMContentLoaded", () => initializePage(document.querySelector(mainSelector)));
  window.addEventListener("scroll", scheduleChapterUpdate, { passive: true });
  window.addEventListener("resize", scheduleChapterUpdate);
  if (topbar) {
    new ResizeObserver(() => {
      document.documentElement.style.setProperty("--site-header-height", `${topbar.offsetHeight}px`);
      scheduleChapterUpdate();
    }).observe(topbar);
  }
  window.roceNavigate = (url, replace = false) =>
    navigate(url, { history: replace ? "replace" : "push" });

  async function navigate(url, options = {}) {
    stopScanStatusPolling();
    const main = document.querySelector(mainSelector);
    if (!main) {
      window.location.assign(url);
      return;
    }

    activeNavigation?.abort();
    const controller = new AbortController();
    activeNavigation = controller;
    main.setAttribute("aria-busy", "true");
    if (navigationStatus) navigationStatus.hidden = false;

    const request = {
      method: options.method || "GET",
      headers: { "X-Requested-With": "XMLHttpRequest" },
      signal: controller.signal
    };
    if (options.body) request.body = options.body;

    try {
      const response = await fetch(url, request);
      if (!response.ok) throw new Error(`Page request failed: ${response.status}`);

      const documentText = await response.text();
      const nextDocument = new DOMParser().parseFromString(documentText, "text/html");
      const nextMain = nextDocument.querySelector(mainSelector);
      if (!nextMain) throw new Error("Page response did not contain the app content.");

      if (options.history === "push") {
        history.replaceState({ ...(history.state || {}), scrollY: window.scrollY }, "");
        history.pushState({ scrollY: 0 }, "", response.url);
      } else if (options.history === "replace") {
        history.replaceState({ scrollY: 0 }, "", response.url);
      }

      main.innerHTML = nextMain.innerHTML;
      renderedPage = window.location.pathname + window.location.search;
      main.removeAttribute("aria-busy");
      if (nextDocument.title) document.title = nextDocument.title;
      executePageScripts(main);
      initializePage(main);

      if (Number.isFinite(options.restoreScroll)) window.scrollTo(0, options.restoreScroll);
      else if (options.history !== "none") window.scrollTo(0, 0);
      main.setAttribute("tabindex", "-1");
      main.focus({ preventScroll: true });
    } catch (error) {
      if (error.name !== "AbortError") window.location.assign(url);
    } finally {
      if (activeNavigation === controller) {
        activeNavigation = null;
        main.removeAttribute("aria-busy");
        if (navigationStatus) navigationStatus.hidden = true;
      }
    }
  }

  function executePageScripts(root) {
    for (const oldScript of root.querySelectorAll("script")) {
      const script = document.createElement("script");
      for (const attribute of oldScript.attributes) script.setAttribute(attribute.name, attribute.value);
      script.textContent = oldScript.textContent;
      oldScript.replaceWith(script);
    }
  }

  function initializePage(root) {
    if (!root) return;
    updateNavigation();
    const chapterNav = initializeFrameworkLayout(root);
    frameworkChapters = Array.from(chapterNav?.querySelectorAll("a[href^='#']") ?? [], link => ({
      link,
      section: document.getElementById(link.hash.slice(1))
    })).filter(chapter => chapter.section);
    scheduleChapterUpdate();
    initializeScreenHistory(root);
    for (const input of root.querySelectorAll('input[data-number-kind="change"]')) updateChangeInput(input);
    const scanPanel = root.querySelector("[data-scan-panel]");
    if (scanPanel) startScanStatusPolling(scanPanel);
    for (const notice of root.querySelectorAll("[data-auto-financial-refresh-stock]")) loadMissingFinancialData(notice);
    for (const panel of root.querySelectorAll("[data-price-data-stock]")) loadDetailPrices(panel);
    for (const details of root.querySelectorAll("details[data-annual-prices-stock][open]")) loadWatchlistPrices(details);
  }

  function initializeScreenHistory(root) {
    const fields = root.querySelector(".historical-filter-grid");
    if (!fields) return;
    const enabled = fields.querySelector('input[type="checkbox"]');
    const years = fields.querySelector("#HistoricalYears");
    const misses = fields.querySelector("#AllowedHistoricalMisses");
    const minimum = fields.querySelector("#MinHistoricalRoce");
    if (!enabled || !years || !misses || !minimum) return;

    if (!fields.closest(".screen-history")) {
      // Keep strict filtering available in the running view until the next server restart.
      const queryKeys = Array.from(new URLSearchParams(window.location.search).keys());
      if (!enabled.checked && !queryKeys.some(key => key.toLowerCase() === "allowedhistoricalmisses")) misses.value = "0";
      updateLegacyScreenHistory(root, fields, enabled, years, misses, minimum);
    }

    const limitMisses = () => {
      const count = years.valueAsNumber;
      if (!Number.isInteger(count) || count < 1 || count > 10) return;
      misses.max = String(count - 1);
      if (misses.valueAsNumber >= count) misses.value = misses.max;
    };
    limitMisses();
    fields.addEventListener("input", event => {
      if (event.target === years) limitMisses();
      if (event.target !== enabled) enabled.checked = true;
    });
  }

  function updateLegacyScreenHistory(root, fields, enabled, years, misses, minimum) {
    const form = fields.closest("form");
    const submit = form.querySelector('button[type="submit"]');
    const section = document.createElement("section");
    section.className = "screen-history";
    section.setAttribute("aria-labelledby", "screen-history-title");
    const title = document.createElement("h2");
    title.id = "screen-history-title";
    title.textContent = "ROCE 連續達標";
    const hint = document.createElement("p");
    hint.className = "screen-history-hint";
    hint.textContent = "從選定的完整年度往回算。允許未達為 0 年時，每年都須達標。期間內每年都須有 ROCE 資料。";
    const labels = new Map([[enabled, "啟用多年度篩選"], [years, "檢查年數"], [minimum, "每年最低 ROCE"], [misses, "允許未達年數"]]);
    for (const [input, label] of labels) input.closest("label").querySelector("span").textContent = label;
    fields.before(section);
    section.append(title, hint, fields);
    const actions = document.createElement("div");
    actions.className = "screen-filter-actions";
    actions.append(submit);
    form.append(actions);
    const oldHint = root.querySelector(".size-note + .hint");
    if (oldHint?.textContent.startsWith("歷史篩選")) oldHint.remove();

    if (!enabled.checked) return;
    const summary = document.createElement("p");
    summary.className = "screen-history-result";
    const strict = misses.value === "0";
    const rule = strict ? "逐年達標" : `允許 ${misses.value} 年未達`;
    const anchor = Number(form.querySelector("#Year")?.value);
    const start = anchor - years.valueAsNumber + 1;
    const period = anchor > 0 ? (start === anchor ? `${anchor} 年` : `${start}–${anchor} 年`) : `最近 ${years.value} 年`;
    const count = root.querySelector(".screen-summary > div:first-child strong")?.textContent.trim();
    summary.textContent = `${period} ${rule} · 年度 ROCE ≥ ${minimum.value}%`;
    if (count) summary.append(` · 通過 ${count} 家`);
    actions.prepend(summary);
    const heading = Array.from(root.querySelectorAll(".screen-table thead th"))
      .find(th => th.textContent.includes("年 ROCE達標"));
    if (strict && heading) heading.textContent = `ROCE 連續達標 ≥ ${years.value} 年`;
  }

  function initializeFrameworkLayout(root) {
    const page = root.querySelector(".framework-page");
    const nav = page?.querySelector(":scope > .framework-section-links");
    if (!nav || page.querySelector(":scope > .framework-content")) return nav;

    // The running server may still serve the old view during a financial data scan.
    const content = document.createElement("div");
    content.className = "framework-content";
    for (const child of Array.from(page.children)) {
      if (child !== nav) content.append(child);
    }
    const label = document.createElement("strong");
    label.className = "framework-chapter-label";
    label.textContent = "本頁章節";
    nav.prepend(label);
    page.append(content);
    return nav;
  }

  function scheduleChapterUpdate() {
    if (frameworkChapters.length === 0 || chapterScrollFrame) return;
    chapterScrollFrame = window.requestAnimationFrame(() => {
      chapterScrollFrame = 0;
      if (frameworkChapters.length === 0) return;
      const chapterNav = frameworkChapters[0].link.parentElement;
      const top = (topbar?.getBoundingClientRect().bottom || 0) +
        (getComputedStyle(chapterNav).flexDirection === "row" ? chapterNav.offsetHeight : 0) + 40;
      let current = frameworkChapters[0];
      for (const chapter of frameworkChapters) {
        if (chapter.section.getBoundingClientRect().top <= top) current = chapter;
      }
      if (window.scrollY > 0 && window.scrollY + window.innerHeight >= document.documentElement.scrollHeight - 2)
        current = frameworkChapters[frameworkChapters.length - 1];

      for (const { link } of frameworkChapters) {
        if (link === current.link) link.setAttribute("aria-current", "location");
        else link.removeAttribute("aria-current");
      }
      if (chapterNav.scrollWidth > chapterNav.clientWidth) {
        const navBounds = chapterNav.getBoundingClientRect();
        const activeBounds = current.link.getBoundingClientRect();
        if (activeBounds.right > navBounds.right) chapterNav.scrollLeft += activeBounds.right - navBounds.right + 8;
        if (activeBounds.left < navBounds.left) chapterNav.scrollLeft -= navBounds.left - activeBounds.left + 8;
      }
    });
  }

  function updateNavigation() {
    const path = window.location.pathname.toLowerCase().replace(/\/$/, "");
    const section = path.startsWith("/finance") ? "/finance"
      : path.startsWith("/stocks/") ? "/stocks/search"
      : path.startsWith("/philosophy/alignment") ? "/philosophy/alignment"
      : path.startsWith("/philosophy/nalandaroce") ? "/philosophy/nalandaroce"
      : path.startsWith("/philosophy") ? "/philosophy/index"
      : path === "" ? "/index" : path;
    for (const link of document.querySelectorAll(".topbar > nav [data-nav-section]")) {
      if (link.dataset.navSection.toLowerCase() === section) link.setAttribute("aria-current", "page");
      else link.removeAttribute("aria-current");
    }
  }

  function setNumeric(node, value, text, kind) {
    if (!node) return;
    node.textContent = text;
    node.classList.add("numeric", `numeric-${kind}`);
    if (value == null) node.dataset.tone = "missing";
    else delete node.dataset.tone;
  }

  function updateChangeInput(input) {
    const value = Number(input.value);
    input.dataset.tone = input.value.trim() === "" || !Number.isFinite(value) ? "missing"
      : value > 0 ? "positive" : value < 0 ? "negative" : "neutral";
  }

  function startScanStatusPolling(panel) {
    stopScanStatusPolling();
    if (panel.dataset.scanStatus !== "Running") return;
    scanPollTimer = window.setTimeout(() => pollScanStatus(panel), 5000);
  }

  function stopScanStatusPolling() {
    if (scanPollTimer !== null) window.clearTimeout(scanPollTimer);
    scanPollTimer = null;
    scanPollController?.abort();
    scanPollController = null;
  }

  async function pollScanStatus(panel) {
    if (!panel.isConnected || panel.dataset.scanStatus !== "Running") return;
    const controller = new AbortController();
    scanPollController = controller;
    try {
      const response = await fetch("/api/market-scan/status", { signal: controller.signal });
      if (!response.ok) throw new Error("掃描進度暫時無法取得。");
      const progress = await response.json();
      if (controller.signal.aborted || !panel.isConnected) return;

      if (Number(progress.status) !== 1) {
        if (window.location.pathname === "/Screen" && window.roceNavigate) {
          window.roceNavigate(window.location.href, true);
        }
        return;
      }

      const completed = Number(progress.completed || 0);
      const total = Number(progress.total || 0);
      const percent = Math.min(100, Math.max(0, Number(progress.percent || 0)));
      const rangeEnd = progress.rangeEndFiscalYear ?? progress.fiscalYear;
      const rangeStart = progress.rangeStartFiscalYear ?? progress.fiscalYear;
      const countNode = panel.querySelector("[data-scan-count]");
      const percentNode = panel.querySelector("[data-scan-percent]");
      const progressBar = panel.querySelector("[data-scan-progress-bar]");
      const rangeNode = panel.querySelector("[data-scan-range]");
      const yearNode = panel.querySelector("[data-scan-year]");
      const successNode = panel.querySelector("[data-scan-success]");
      const failedNode = panel.querySelector("[data-scan-failed]");
      const currentStockWrap = panel.querySelector("[data-scan-current-stock-wrap]");
      const currentStockNode = panel.querySelector("[data-scan-current-stock]");

      if (countNode) countNode.textContent = `${formatInteger(completed)} / ${formatInteger(total)}`;
      if (percentNode) percentNode.textContent = `${percent.toFixed(1)}%`;
      if (progressBar) progressBar.style.width = `${percent}%`;
      if (rangeNode) rangeNode.textContent = `範圍 ${rangeEnd} 至 ${rangeStart}`;
      if (yearNode) yearNode.textContent = String(progress.fiscalYear);
      if (successNode) successNode.textContent = formatInteger(progress.success);
      if (failedNode) failedNode.textContent = formatInteger(progress.failed);
      if (currentStockNode) currentStockNode.textContent = progress.currentStockNo || "";
      if (currentStockWrap) currentStockWrap.hidden = !progress.currentStockNo;
    } catch (error) {
      if (error.name !== "AbortError" && panel.isConnected) {
        const status = panel.querySelector("[data-scan-status-label]");
        if (status) status.title = "掃描進度暫時無法更新，稍後會自動重試。";
      }
    } finally {
      if (scanPollController === controller) scanPollController = null;
    }

    if (!controller.signal.aborted && panel.isConnected && panel.dataset.scanStatus === "Running") {
      scanPollTimer = window.setTimeout(() => pollScanStatus(panel), 5000);
    }
  }

  async function loadMissingFinancialData(notice) {
    const stockNo = notice.dataset.autoFinancialRefreshStock;
    if (!stockNo || financialRefreshStarted.has(stockNo)) return;
    financialRefreshStarted.add(stockNo);
    notice.textContent = "部分財報欄位尚未取得，正在背景補抓；頁面可繼續使用。";
    const requestedUrl = window.location.href;
    try {
      const response = await fetch(`/api/stocks/${encodeURIComponent(stockNo)}/refresh-missing`, { method: "POST" });
      if (!response.ok) throw new Error("財報補抓失敗。");
      const result = await response.json();
      notice.textContent = result.message || "背景補抓已完成。";
      if (result.success && window.location.href === requestedUrl && window.roceNavigate) {
        window.roceNavigate(requestedUrl, true);
      }
    } catch {
      notice.textContent = "背景補抓暫時失敗；可按「重新抓取資料」再次嘗試。";
    }
  }

  document.addEventListener("toggle", (event) => {
    const details = event.target;
    if (details instanceof HTMLDetailsElement && details.open && details.dataset.annualPricesStock) {
      loadWatchlistPrices(details);
    }
  }, true);

  async function loadWatchlistPrices(details) {
    if (details.dataset.pricesLoaded === "true" || details.dataset.pricesLoading === "true") return;
    details.dataset.pricesLoading = "true";
    const stockNo = details.dataset.annualPricesStock;
    const years = details.dataset.annualPricesYears || "";
    try {
      const query = new URLSearchParams({ years });
      const response = await fetch(`/api/stocks/${encodeURIComponent(stockNo)}/annual-prices?${query}`);
      if (!response.ok) throw new Error("年度股價暫時無法取得。");
      const prices = await response.json();
      const byYear = new Map(prices.map((item) => [Number(item.fiscalYear), item]));
      for (const closeCell of details.querySelectorAll("[data-annual-close]")) {
        const year = Number(closeCell.dataset.annualClose);
        const price = byYear.get(year)?.close;
        setNumeric(closeCell, price, price == null ? "—" : formatNumber(price), "amount");
        const peCell = details.querySelector(`[data-annual-pe="${year}"]`);
        const eps = Number(peCell?.dataset.eps);
        const pe = price > 0 && eps > 0 ? price / eps : null;
        setNumeric(peCell, pe, pe == null ? "—" : formatNumber(pe), "rate");
      }
      details.dataset.pricesLoaded = "true";
    } catch {
      const summary = details.querySelector("summary");
      if (summary) summary.title = "年度股價載入失敗，重新展開即可重試。";
    } finally {
      delete details.dataset.pricesLoading;
    }
  }

  async function loadDetailPrices(panel) {
    if (panel.dataset.pricesLoaded === "true" || panel.dataset.pricesLoading === "true") return;
    panel.dataset.pricesLoading = "true";
    const stockNo = panel.dataset.priceDataStock;
    const status = panel.querySelector("[data-price-data-status]");
    try {
      const response = await fetch(`/api/stocks/${encodeURIComponent(stockNo)}/price-data`);
      if (!response.ok) throw new Error("行情資料暫時無法取得。");
      const data = await response.json();
      const latestClose = data.latestDailyClose;

      for (const average of data.movingAverages || []) {
        const value = average.value;
        const valueNode = panel.querySelector(`[data-ma-value="${average.tradingDays}"]`);
        const statusNode = panel.querySelector(`[data-ma-status="${average.tradingDays}"]`);
        const distanceNode = panel.querySelector(`[data-ma-distance="${average.tradingDays}"]`);
        setNumeric(valueNode, value, value == null ? "—" : `${formatNumber(value)} 元`, "amount");
        if (statusNode) statusNode.textContent = value == null
          ? `尚缺 ${Math.max(0, average.tradingDays - data.dailyPriceCount)} 個交易日`
          : `最近 ${average.tradingDays} 個交易日`;
        if (distanceNode) {
          const gap = value > 0 && latestClose != null ? (latestClose - value) / value * 100 : null;
          const rounded = gap == null ? null : Number(formatNumber(Math.abs(gap)).replace(/,/g, ""));
          const direction = rounded === 0 ? 0 : Math.sign(gap ?? 0);
          distanceNode.classList.add("numeric");
          distanceNode.dataset.tone = gap == null ? "missing" : direction > 0 ? "positive" : direction < 0 ? "negative" : "neutral";
          distanceNode.classList.toggle("tw-rise", direction > 0);
          distanceNode.classList.toggle("tw-fall", direction < 0);
          distanceNode.textContent = gap == null ? "暫缺現價比較"
            : `${direction === 0 ? "＝ 現價與均線持平" : direction > 0 ? "▲ 現價高於均線" : "▼ 現價低於均線"} ${formatNumber(Math.abs(gap))}%`;
        }
      }

      const annualPrices = data.annualPrices || [];
      const peValues = [];
      for (const price of annualPrices) {
        const year = Number(price.fiscalYear);
        const peNode = document.querySelector(`${mainSelector} [data-year-pe="${year}"]`);
        const staticPeNode = document.querySelector(`${mainSelector} [data-static-pe-year="${year}"]`);
        const staticPbNode = document.querySelector(`${mainSelector} [data-static-pb-year="${year}"]`);
        if (peNode && price.staticPe != null) peValues.push(price.staticPe);
        setNumeric(peNode, price.staticPe, price.staticPe == null ? "—" : `${formatNumber(price.staticPe)}x`, "rate");
        setNumeric(staticPeNode, price.staticPe, price.staticPe == null ? "—" : formatNumber(price.staticPe), "rate");
        setNumeric(staticPbNode, price.staticPb, price.staticPb == null ? "—" : formatNumber(price.staticPb), "rate");

        const tooltip = price.close == null
          ? "年度股價參考：尚無官方收盤資料"
          : `年度末收盤價：${formatNumber(price.close)} 元（交易日 ${price.tradingDate || "日期不明"}）\nEPS：${price.eps == null ? "無資料" : `${formatNumber(price.eps)} 元`}\n本益比：${price.staticPe == null ? "無法計算" : `${formatNumber(price.staticPe)} 倍`}`;
        for (const node of document.querySelectorAll(`${mainSelector} [data-annual-tooltip-year="${year}"]`)) {
          node.title = tooltip;
          node.dataset.tooltip = tooltip;
        }
      }

      peValues.sort((a, b) => a - b);
      const medianNode = document.querySelector(`${mainSelector} [data-median-pe]`);
      if (medianNode) {
        if (peValues.length) {
          const middle = Math.floor(peValues.length / 2);
          const median = peValues.length % 2 ? peValues[middle] : (peValues[middle - 1] + peValues[middle]) / 2;
          medianNode.textContent = `本益比中位數：${formatNumber(median)} 倍`;
        } else medianNode.textContent = "本益比：無資料";
      }

      const countNode = document.querySelector(`${mainSelector} [data-daily-price-count]`);
      if (countNode) countNode.textContent = String(data.dailyPriceCount || 0);
      if (status) status.textContent = "行情資料已載入。";
      panel.dataset.pricesLoaded = "true";
    } catch {
      if (status) status.textContent = "行情資料暫時無法取得；可稍後重整頁面再試。";
    } finally {
      delete panel.dataset.pricesLoading;
    }
  }

  function formatNumber(value) {
    return new Intl.NumberFormat("zh-TW", { minimumFractionDigits: 2, maximumFractionDigits: 2 }).format(value);
  }

  function formatInteger(value) {
    return new Intl.NumberFormat("zh-TW", { maximumFractionDigits: 0 }).format(Number(value || 0));
  }

  document.addEventListener("submit", (event) => {
    const button = event.submitter;
    if (!button || button.dataset.confirm) return;

    const form = event.target;
    const originalMarkup = button.innerHTML;
    const label = button.querySelector("[data-button-label]");
    const status = form.querySelector("[data-progress-status]");
    const timeout = Number(button.dataset.busyTimeout || 45000);

    button.disabled = true;
    button.classList.add("is-loading");
    button.setAttribute("aria-busy", "true");
    if (label) label.textContent = button.dataset.progressLabel || "處理中…";
    else button.textContent = "處理中…";
    if (status) {
      status.hidden = false;
      status.textContent = button.dataset.progressStatus || status.textContent;
    }

    if (timeout > 0) {
      window.setTimeout(() => {
        button.disabled = false;
        button.classList.remove("is-loading");
        button.removeAttribute("aria-busy");
        button.innerHTML = originalMarkup;
        if (status) status.hidden = true;
      }, timeout);
    }
  });
})();
