import getSchemas from "@hooks/GetSchemas";
import { printOperation, printTable } from "./pdfLayout";

const referenceName = (reference) => reference?.split("/").pop();
const schemaReference = (schema) => schema?.$ref ?? schema?.allOf?.[0]?.$ref ?? schema?.items?.$ref;

export function generatePdf({ pdf, data, openApiData, method, mainInputClass, pathObject, pathname, controllerName }) {
  const operation = pathObject[method];
  const title = operation.summary || pathname.replace("/api/", "");
  const page = pdf.getNumberOfPages() + 1;
  let y = printOperation(
    pdf, title, method, pathname,
    `${openApiData?.endpoint || ""}${controllerName || "{ControllerName}"}/{MethodName}`,
  );
  const printed = new Set();

  const table = (heading, columns, rows, widths) => {
    y = printTable(pdf, y, heading, columns, rows, widths);
  };

  function printSchema(reference) {
    if (!reference || printed.has(reference)) return;
    printed.add(reference);
    const schema = getSchemas({ data, ref: reference });
    const name = referenceName(reference);
    if (schema?.properties) {
      const properties = Object.entries(schema.properties);
      if (!properties.length) return;
      table(`ویژگی‌های کلاس ${name}`, ["نوع‌پذیری null", "شرح فیلد", "نوع فیلد", "نام فیلد"],
        properties.map(([field, property]) => [
          property?.nullable ? "بله" : "خیر",
          property?.description,
          referenceName(schemaReference(property)) ?? (property?.type === "number" ? "decimal" : property?.type),
          field,
        ]), [25, 61, 43, 45]);
      properties.forEach(([, property]) => printSchema(schemaReference(property)));
    } else {
      table(`ویژگی‌های کلاس ${name}`, ["نوع فیلد"], [[schema?.type]], [174]);
      if (schema?.enum) {
        table(`مقادیر Enum در ${name}`, ["مقدار", "توضیحات", "نام"],
          schema.enum.map((value, index) => [
            value, schema["x-enum-descriptions"]?.[index] ?? "—", schema["x-enum-varnames"]?.[index] ?? "—",
          ]), [25, 89, 60]);
      }
    }
  }

  const multipart = operation.requestBody?.content?.["multipart/form-data"];
  if (typeof mainInputClass === "string" && mainInputClass) {
    table("پارامترهای ورودی", ["شرح فیلد", "نام فیلد", "نوع فیلد"],
      [[operation.requestBody?.description ?? "داده‌های ورودی عملیات", "inputModel", referenceName(mainInputClass)]],
      [78, 42, 54]);
    printSchema(mainInputClass);
  } else if (operation.parameters) {
    table("پارامترهای ورودی", ["شرح فیلد", "نام فیلد", "نوع فیلد"],
      operation.parameters.map(({ description, name, schema }) => [description, name, referenceName(schema?.$ref) ?? schema?.type]),
      [78, 48, 48]);
    operation.parameters.forEach(({ schema }) => printSchema(schema?.$ref));
  } else if (multipart?.schema?.properties) {
    const fields = Object.entries(multipart.schema.properties);
    table("داده‌های فرم", ["نوع فیلد", "نام فیلد"],
      fields.map(([field, schema]) => [referenceName(schema.$ref) ?? schema.type, field]), [87, 87]);
    fields.forEach(([, schema]) => printSchema(schema.$ref));
  }

  const responses = Object.entries(operation.responses || {});
  const responseRef = (response) => response?.content?.["application/json"]?.schema?.$ref;
  table("پارامترهای خروجی", ["نوع خروجی", "خروجی", "شرح", "وضعیت"],
    responses.map(([status, response]) => ["کلاس", referenceName(responseRef(response)), response.description, status]),
    [25, 48, 79, 22]);
  responses.forEach(([, response]) => printSchema(responseRef(response)));
  return { title, page };
}
