import jsPDF from "jspdf";
import "jspdf-autotable";
import regular from "@assets/fonts/Vazir-Medium.ttf";
import bold from "@assets/fonts/Vazir-Bold.ttf";
import theme from "@sass/abstracts/_design.scss";

const left = 18;
const right = 210 - left;
const width = right - left;
const top = 27;
const bottom = 274;
const rtl = /[\u0600-\u06ff\ufb50-\ufdff\ufe70-\ufefc]/u;
const lineHeight = (size) => size * 0.48;

async function fontData(url) {
  const response = await fetch(url);
  if (!response.ok) throw new Error("Unable to load PDF font");
  const buffer = new Uint8Array(await response.arrayBuffer());
  let binary = "";
  for (const byte of buffer) binary += String.fromCharCode(byte);
  return btoa(binary);
}

let fonts;
async function drawLogo(pdf, url) {
  if (!url) return false;
  try {
    const image = new Image();
    image.crossOrigin = "anonymous";
    image.src = url;
    await image.decode();
    const canvas = document.createElement("canvas");
    const scale = 240 / Math.max(image.naturalWidth, image.naturalHeight);
    canvas.width = Math.max(1, Math.round(image.naturalWidth * scale));
    canvas.height = Math.max(1, Math.round(image.naturalHeight * scale));
    canvas.getContext("2d").drawImage(image, 0, 0, canvas.width, canvas.height);
    const w = canvas.width / 10;
    const h = canvas.height / 10;
    pdf.addImage(canvas.toDataURL(), "PNG", right - w, 26, w, h);
    return true;
  } catch {
    return false;
  }
}

function textOptions(text, align) {
  return { align, isInputVisual: false, isOutputVisual: true, isInputRtl: rtl.test(text), isOutputRtl: false, isSymmetricSwapping: true };
}

function drawText(pdf, lines, x, y, align = "right") {
  const size = pdf.getFontSize();
  lines.forEach((line, index) => pdf.text(line, x, y + index * lineHeight(size), textOptions(line, align)));
}

function wrap(pdf, value, maxWidth) {
  // Shape before measuring so joined Persian glyphs determine line width.
  return pdf.splitTextToSize(pdf.processArabic(String(value)), maxWidth);
}

function typography(pdf, size, color, weight = "normal") {
  pdf.setFont("Vazir", weight).setFontSize(size).setTextColor(color);
}

export async function createDocument(project, service, subtitle) {
  const pdf = new jsPDF({ format: "a4", unit: "mm", putOnlyUsedFonts: true, compress: true });
  fonts ??= Promise.all([fontData(regular), fontData(bold)]).catch((error) => {
    fonts = undefined;
    throw error;
  });
  const [normalData, boldData] = await fonts;
  pdf.addFileToVFS("Vazir-Medium.ttf", normalData);
  pdf.addFileToVFS("Vazir-Bold.ttf", boldData);
  pdf.addFont("Vazir-Medium.ttf", "Vazir", "normal");
  pdf.addFont("Vazir-Bold.ttf", "Vazir", "bold");

  const title = project.document.title || "راهنمای API";
  const entries = [
    ["سرویس", service.persianTitle],
    ["سازمان یا پیمانکار", project.document.organization],
    ["نسخه سند", project.document.version],
    ["تاریخ تهیه یا انتشار", project.document.date],
    ["طبقه‌بندی", project.document.classification],
  ].filter(([, value]) => value);

  pdf.setProperties({ title, subject: project.title || project.name });
  pdf.setFillColor(theme.accent).rect(left, 17, width, 1.4, "F");
  const hasLogo = await drawLogo(pdf, project.institution.logo);
  if (project.institution.name) {
    typography(pdf, 13, theme.accent, "bold");
    drawText(pdf, wrap(pdf, project.institution.name, width - (hasLogo ? 32 : 0)), right - (hasLogo ? 32 : 0), 39);
  }

  let y = 81;
  const block = (value, size, color, weight, align = "right") => {
    if (!value) return;
    typography(pdf, size, color, weight);
    const lines = wrap(pdf, value, width);
    drawText(pdf, lines, align === "right" ? right : left, y, align);
    y += lines.length * lineHeight(size) + 5;
  };
  block(title, 28, theme.ink, "bold");
  block([project.document.subtitle, subtitle].filter(Boolean).join(" | "), 12, theme.muted);
  y += 14;
  block(project.title || project.name, 17, theme.accent, "bold");
  block(project.englishTitle, 10, theme.muted, "normal", "left");

  if (entries.length) {
    pdf.autoTable({
      body: entries.map(([label, value]) => [value, label]),
      startY: y + 10,
      margin: { left, right: left, bottom: 20 },
      theme: "plain",
      styles: { font: "Vazir", fontSize: 10, cellPadding: 3, halign: "right", textColor: theme.ink },
      alternateRowStyles: { fillColor: theme.tint },
      columnStyles: { 1: { cellWidth: 48, fontStyle: "bold", textColor: theme.accent } },
      didDrawCell: drawCellText,
      willDrawCell: hideCellText,
    });
  }
  return pdf;
}

// AutoTable owns layout and splitting. Draw each cell with explicit bidi options.
const cellLines = new WeakMap();
function hideCellText({ cell }) {
  cellLines.set(cell, cell.text);
  cell.text = [];
}

function drawCellText({ cell, doc }) {
  const lines = cellLines.get(cell);
  cell.text = lines;
  const align = cell.styles.halign;
  const x = align === "right" ? cell.x + cell.width - cell.padding("right") : cell.x + cell.padding("left");
  const fontHeight = cell.styles.fontSize / doc.internal.scaleFactor;
  lines.forEach((line, index) => doc.text(line, x, cell.y + cell.padding("top") + fontHeight * 0.85 + index * fontHeight * doc.getLineHeightFactor(), textOptions(line, align)));
}

export function printTable(pdf, y, heading, columns, rows, widths) {
  typography(pdf, 12, theme.accent, "bold");
  const lines = wrap(pdf, heading, width);
  const height = lines.length * lineHeight(12);
  if (y + height + 27 > bottom) {
    pdf.addPage();
    y = top;
  }
  drawText(pdf, lines, right, y);
  pdf.autoTable({
    head: [columns],
    body: rows,
    startY: y + height,
    margin: { left, right: left, top, bottom: 297 - bottom },
    theme: "striped",
    showHead: "everyPage",
    rowPageBreak: "avoid",
    styles: { font: "Vazir", fontSize: 9.5, cellPadding: 3, overflow: "linebreak", textColor: theme.ink },
    headStyles: { fillColor: theme.accent, textColor: theme.surface, fontStyle: "bold" },
    alternateRowStyles: { fillColor: theme.tint },
    columnStyles: Object.fromEntries(widths.map((cellWidth, index) => [index, { cellWidth }])),
    didParseCell: ({ cell }) => {
      cell.styles.halign = rtl.test(cell.text.join(" ")) ? "right" : "left";
      cell.text = cell.text.map((line) => pdf.processArabic(line));
    },
    willDrawCell: hideCellText,
    didDrawCell: drawCellText,
  });
  return pdf.lastAutoTable.finalY + 10;
}

export function printOperation(pdf, title, method, path, endpoint) {
  pdf.addPage();
  pdf.setFillColor(theme.tint).rect(left, top, width, 10, "F");
  typography(pdf, 10, theme.accent, "bold");
  drawText(pdf, [method.toUpperCase()], left + 3, top + 6.5, "left");
  typography(pdf, 16, theme.ink, "bold");
  const lines = wrap(pdf, title, width);
  drawText(pdf, lines, right, top + 21);
  let y = top + 24 + lines.length * lineHeight(16);
  typography(pdf, 10, theme.muted);
  for (const value of [path, endpoint]) {
    const pathLines = wrap(pdf, value, width);
    drawText(pdf, pathLines, left, y, "left");
    y += pathLines.length * lineHeight(10) + 3;
  }
  return y + 6;
}

export function printIndex(pdf, items) {
  if (!items.length) return;
  const pages = [[]];
  let y = 44;
  typography(pdf, 11, theme.ink);
  for (const item of items) {
    const lines = wrap(pdf, item.title, width - 18);
    const rowHeight = Math.max(10, lines.length * lineHeight(11) + 4);
    if (y + rowHeight > bottom) {
      pages.push([]);
      y = 44;
    }
    pages[pages.length - 1].push({ ...item, lines, y, rowHeight });
    y += rowHeight;
  }
  // Insert all index pages before creating links so destinations use final numbers.
  pages.forEach((_, index) => pdf.insertPage(index + 2));
  pages.forEach((itemsOnPage, index) => {
    pdf.setPage(index + 2);
    typography(pdf, 18, theme.ink, "bold");
    drawText(pdf, ["فهرست عملیات"], right, 34);
    for (const item of itemsOnPage) {
      typography(pdf, 11, theme.ink);
      drawText(pdf, item.lines, right, item.y);
      typography(pdf, 10, theme.accent, "bold");
      drawText(pdf, [String(item.page + pages.length)], left + 2, item.y, "left");
      pdf.setDrawColor(theme.line).line(left, item.y + item.rowHeight - 5, right, item.y + item.rowHeight - 5);
      pdf.link(left, item.y - 5, width, item.rowHeight, { pageNumber: item.page + pages.length });
    }
  });
}

export function finishDocument(pdf, project, filename) {
  const count = pdf.getNumberOfPages();
  for (let page = 2; page <= count; page++) {
    pdf.setPage(page);
    pdf.setDrawColor(theme.line).setLineWidth(0.25);
    pdf.line(left, 19, right, 19);
    pdf.line(left, 281, right, 281);
    typography(pdf, 9, theme.muted);
    const name = project.institution.name || project.name;
    if (name) drawText(pdf, [wrap(pdf, name, width)[0]], right, 15);
    drawText(pdf, [`${page} / ${count}`], left, 287, "left");
  }
  pdf.save(filename.replace(/[<>:"/\\|?*]/g, "_"));
}

