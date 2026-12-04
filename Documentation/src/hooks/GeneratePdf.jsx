import "jspdf-autotable";
import moment from "jalali-moment";

// project imports
import VazirMedium from "@assets/fonts/Vazir-Medium.ttf";
import bracesAsteriskIcon from "@assets/images/braces-asterisk-icon.png";
import bracets from "@assets/images/bracets.png";
import logo from "@assets/images/arka.png";
import formIcon from "@assets/images/orange-pages.png";
import theme from "@sass/abstracts/_variables.scss";
import getSchemas from "@hooks/GetSchemas";

// ==============================|| ALL FUNCTIONS RELATED TO PDF GENERATION ||============================== //

const generateFormData = ({
  allClassesRef,
  setAllClassesRef,
  pdf,
  encoding,
  data,
}) => {
  const classesList = [];
  pdf.addImage(formIcon, "PNG", 195, 78, 5, 5);
  pdf.text("form data", 193, 82, null, null, "right");
  const enumData = Object.entries(encoding).map((item) => {
    if (item[1]?.$ref) {
      classesList.push(item[1]?.$ref);
      return [`${item[1]?.$ref.split("/")[3]} کلاس `, item[0]];
    } else {
      return [item[1]?.type, item[0]];
    }
  });
  pdf.autoTable({
    columns: ["نوع فیلد", "نام فیلد"],
    body: enumData,
    margin: { horizontal: 10 },
    startY: 86,
    bodyStyles: { valign: "top" },
    styles: {
      minCellHeight: 9,
      halign: "center",
      valign: "top",
      fontSize: 10,
      fontStyle: "Vazir",
      font: "Vazir",
      overflow: "linebreak",
    },
    columnStyles: {
      0: { cellWidth: 50 },
      1: { cellWidth: "auto" },
    },
    theme: "striped",
    showHead: "everyPage",
    // didDrawPage: function (data) {
    //   // Header
    //   pdf.setFontSize(20);
    //   pdf.setTextColor(40);
    //   // pdf.text("Report", data.settings.margin.left, 22);

    //   // Footer
    //   var str = "Page " + pdf.internal.getNumberOfPages();

    //   pdf.setFontSize(10);

    //   // jsPDF 1.4+ uses getWidth, <1.4 uses .width
    //   var pageSize = pdf.internal.pageSize;
    //   var pageHeight = pageSize.height
    //     ? pageSize.height
    //     : pageSize.getHeight();
    //   pdf.text(str, data.settings.margin.left, pageHeight - 10);
    // },
  });
  if (classesList.length > 0) {
    classesList.map(
      (classRef) =>
        !allClassesRef.includes(classRef) &&
        generateClassProperties({
          allClassesRef,
          setAllClassesRef,
          pdf,
          classRef,
          data,
        })
    );
  }
};

const generateEnum = ({ pdf, classProperties, classRef }) => {
  pdf.addImage(bracets, "PNG", 195, pdf.lastAutoTable.finalY + 6, 6, 6);
  pdf.text(
    `${classRef.split("/")[3]} ورودی Enum `,
    195,
    pdf.lastAutoTable.finalY + 10,
    null,
    null,
    "right"
  );
  const enumData = classProperties?.enum.map((item, index) => {
    return [
      item,
      classProperties?.["x-enum-descriptions"][index],
      classProperties?.["x-enum-varnames"][index],
    ];
  });
  pdf.autoTable({
    columns: ["مقدار", "توضیحات", "نام"],
    body: enumData,
    margin: { horizontal: 10 },
    startY: pdf.lastAutoTable.finalY + 13,
    bodyStyles: { valign: "top" },
    columnStyles: {
      0: { cellWidth: 20 },
      1: { cellWidth: 60 },
      2: { cellWidth: "auto" },
    },
    styles: {
      minCellHeight: 9,
      halign: "center",
      valign: "top",
      fontSize: 10,
      fontStyle: "Vazir",
      font: "Vazir",
      overflow: "linebreak",
    },
    theme: "striped",
    showHead: "everyPage",
    // didDrawPage: function (data) {
    //   // Header
    //   pdf.setFontSize(20);
    //   pdf.setTextColor(40);
    //   // pdf.text("Report", data.settings.margin.left, 22);

    //   // Footer
    //   var str = "Page " + pdf.internal.getNumberOfPages();

    //   pdf.setFontSize(10);

    //   // jsPDF 1.4+ uses getWidth, <1.4 uses .width
    //   var pageSize = pdf.internal.pageSize;
    //   var pageHeight = pageSize.height
    //     ? pageSize.height
    //     : pageSize.getHeight();
    //   pdf.text(str, data.settings.margin.left, pageHeight - 10);
    // },
  });
};

const generateResponse = ({
  allClassesRef,
  setAllClassesRef,
  pdf,
  pathObject,
  method,
  data,
}) => {
  const responseObj = Object.entries(pathObject[method]?.responses);
  const classesList = [];
  const tableData = responseObj.map((item) => {
    classesList.push(item[1]?.content?.["application/json"]?.schema?.$ref);
    return [
      "کلاس",
      item[1]?.content?.["application/json"]?.schema?.$ref.split("/")[3],
      item[1]?.description,
      item[0],
    ];
  });
  pdf.setTextColor(theme.blue);
  pdf.text(
    "پارامترهای خروجی •",
    200,
    pdf?.lastAutoTable?.finalY ? pdf.lastAutoTable.finalY + 30 : 72,
    null,
    null,
    "right"
  );
  pdf.setTextColor(theme.black);
  pdf.autoTable({
    columns: ["نوع خروجی", "خروجی", "شرح", "status"],
    body: tableData,
    margin: { top: 10 },
    bodyStyles: { valign: "top" },
    columnStyles: {
      0: { cellWidth: 20 },
      1: { cellWidth: 50 },
      2: { cellWidth: "auto" },
      3: { cellWidth: 20 },
    },
    startY: pdf?.lastAutoTable?.finalY ? pdf.lastAutoTable.finalY + 33 : 82,
    styles: {
      minCellHeight: 9,
      halign: "center",
      valign: "top",
      fontSize: 10,
      fontStyle: "Vazir",
      font: "Vazir",
    },
    theme: "striped",
    showHead: "everyPage",
  });
  if (classesList.length > 0) {
    classesList.map(
      (classRef) =>
        !allClassesRef.includes(classRef) &&
        generateClassProperties({
          allClassesRef,
          setAllClassesRef,
          pdf,
          classRef,
          data,
        })
    );
  }
};

const generateClassProperties = ({
  pdf,
  classRef,
  allClassesRef,
  setAllClassesRef,
  prevClasseRef = allClassesRef,
  data,
}) => {
  if (
    !!classRef &&
    prevClasseRef.filter((item) => item == classRef)?.length !== 2
  ) {
    let finalY = pdf.lastAutoTable.finalY;
    pdf.addImage(bracesAsteriskIcon, "PNG", 195, finalY + 17, 5, 5);

    pdf.text(
      `${classRef.split("/")[3]} ویژگی های کلاس `,
      195,
      finalY + 20,
      null,
      null,
      "right"
    );
    const classProperties = getSchemas({ data, ref: classRef });
    if (!!classProperties?.properties) {
      const refrences = [];
      const tableData = Object.entries(classProperties?.properties).map(
        (item) => {
          if (
            (!!item[1]?.$ref && !allClassesRef.includes(item[1]?.$ref)) ||
            (!!item[1]?.items?.$ref &&
              !allClassesRef.includes(item[1]?.items?.$ref))
          ) {
            refrences.push(
              !!item[1]?.$ref ? item[1]?.$ref : item[1]?.items?.$ref
            );

            return [
              "-",
              "کلاس",
              !!item[1]?.$ref
                ? item[1]?.$ref?.split("/")[3]
                : item[1]?.items?.$ref.split("/")[3],
              item[0],
            ];
          } else {
            return [
              item[1]?.nullable ? "بله" : "خیر",
              item[1]?.description,
              item[1]?.type === "number" ? "decimal" : item[1]?.type,
              item[0],
            ];
          }
        }
      );
      if (tableData?.length > 0) {
        pdf.autoTable({
          columns: ["is nullable", "شرح فیلد", "نوع فیلد", "نام فیلد"],
          body: tableData,
          margin: { top: 10 },
          bodyStyles: { valign: "top" },
          columnStyles: {
            0: { cellWidth: 20 },
            1: { cellWidth: 40 },
            2: { cellWidth: 40 },
            3: { cellWidth: "auto" },
          },
          startY: pdf.lastAutoTable.finalY + 23.5,
          styles: {
            minCellHeight: 9,
            halign: "center",
            valign: "top",
            fontSize: 10,
            fontStyle: "Vazir",
            font: "Vazir",
            overflow: "linebreak",
          },
          theme: "striped",
          showHead: "everyPage",
        });
        if (refrences.length !== 0) {
          refrences.map((item) => {
            if (allClassesRef.includes(item)) {
              return;
            } else {
              generateClassProperties({
                pdf,
                allClassesRef,
                setAllClassesRef,
                classRef: item,
                prevClasseRef: [...prevClasseRef, item],
                data,
              });
            }
          });
        }
      }
    } else {
      pdf.autoTable({
        columns: ["نوع فیلد"],
        body: [[classProperties?.type]],
        margin: { top: 10 },
        startY: pdf.lastAutoTable.finalY + 23.5,
        columnStyles: {
          0: { cellWidth: "auto" },
        },
        styles: {
          minCellHeight: 9,
          halign: "center",
          valign: "top",
          fontSize: 10,
          fontStyle: "Vazir",
          font: "Vazir",
        },
        theme: "striped",
        showHead: "everyPage",
      });
      if (!!classProperties?.enum) {
        generateEnum({ pdf, classProperties, classRef });
      }
    }
  } else {
    setAllClassesRef([...new Set([...allClassesRef, ...prevClasseRef])]);
  }
};

const generateCover = ({ pdf, persianTitle }) => {
  pdf.addFont(VazirMedium, "Vazir", "normal");
  pdf.setFont("Vazir"); // set font
  pdf.setFontSize(11);
  pdf.addImage(logo, "PNG", 170, 5, 30, 12);

  const date = moment().locale("fa").format("YYYY/MM/DD");
  pdf.text(date, 10, 13);
  pdf.setFontSize(9);

  pdf.text("بسمه تعالی", 105, 30, null, null, "center");
  pdf.setFontSize(22);

  pdf.text("رهیـــافت داده پـــردازی آرکـــا", 105, 80, null, null, "center");
  pdf.setLineWidth(0.1);
  pdf.line(10, 125, 200, 125);
  pdf.setFontSize(14);

  pdf.text(` راهنمای ${persianTitle}`, 105, 135, null, null, "center");
  pdf.setLineWidth(0.1);
  pdf.line(10, 145, 200, 145);
  pdf.setFontSize(12);

  pdf.addImage(logo, "PNG", 45, 205, 120, 48);
  pdf.setTextColor(theme.blue);

  pdf.text(date, 105, 260, null, null, "center");
  pdf.setFontSize(10);
};

// ایجاد صفحات فهرست
const generateIndex = ({ pdf, indexList }) => {
  const howManyPagesAreIndex =
    indexList?.length > 0 ? Math.ceil((indexList?.length - 1) / 25) : 1;
  let counterPageGeneration = 0;
  indexList.map((item, index) => {
    // بعد از هر 25 سرویس یک صفحه جدید با بوردر و هدر ایجاد می کند.
    if (index % 25 === 0) {
      pdf.addPage("a4", "p");

      pdf.setFontSize(16);
      pdf.setTextColor(theme.blue);
      pdf.text("فــهرســـت", 105, 20, null, null, "center");
      pdf.setTextColor(theme.black);
      pdf.setFontSize(10);

      pdf.rect(
        5,
        10,
        pdf.internal.pageSize.width - 10,
        pdf.internal.pageSize.height - 20,
        "S"
      );
      pdf.movePage(
        pdf.internal.getNumberOfPages(),
        2 + counterPageGeneration++
      );
    }
    pdf.setFontSize(10);
    pdf.setTextColor(theme.blue);
    pdf.text(
      ` . ${index + 1}`,
      190,
      40 + (index % 25) * 10,
      null,
      null,
      "right"
    );
    pdf.setTextColor(theme.black);
    pdf.setFontSize(10);
    pdf.textWithLink(item?.methodName, 183, 40 + (index % 25) * 10, {
      pageNumber: item?.pageNumber + howManyPagesAreIndex,
      align: "right",
    });
    pdf.textWithLink(
      JSON.stringify(item?.pageNumber + howManyPagesAreIndex),
      20,
      40 + (index % 25) * 10,
      {
        pageNumber: item?.pageNumber + howManyPagesAreIndex,
      }
    );
  });
};

const generatePdf = ({
  pdf,
  data,
  openApiData,
  method,
  mainInputClass,
  pathObject,
  pathname,
  allClassesRef,
  setAllClassesRef,
  controllerName,
  setIndexList = () => {},
  indexList = [],
}) => {
  console.log(mainInputClass);
  pdf.addPage("a4", "p");

  pdf.setTextColor(theme.blue);
  pdf.text(":آدرس وب سرویس", 200, 17, null, null, "right");
  pdf.text(
    `${openApiData?.endpoint}${
      controllerName ? controllerName : `{ ControllerName }`
    }/{MethodName} `,
    10,
    25,
    null,
    null,
    "left"
  );
  pdf.setDrawColor(theme.blue);
  pdf.setLineWidth(0.1);
  pdf.line(10, 35, 200, 35);
  pdf.line(10, 35.5, 200, 35.5);

  pdf.setFontSize(15);
  pdf.setTextColor(theme.blue);
  pdf.text(` . ${indexList.length + 1}`, 200, 46.5, null, null, "right");

  pdf.setFontSize(11);
  pdf.setTextColor(theme.black);
  pdf.text(
    !!pathObject[method]?.summary
      ? pathObject[method]?.summary
      : pathname.replace("/api/", ""),
    190,
    46,
    null,
    null,
    "right"
  );

  pdf.text(pathname.replace("/api/", ""), 10, 54, null, null, "left");
  pdf.text(`method: ${method}`, 10, 62, null, null, "left");
  setIndexList({
    methodName: !!pathObject[method]?.summary
      ? pathObject[method]?.summary
      : pathname.replace("/api/", ""),
    pageNumber: pdf.internal.getCurrentPageInfo().pageNumber,
  });

  if (method === "post") {
  }
  if (!!mainInputClass && typeof mainInputClass !== "object") {
    pdf.setTextColor(theme.blue);
    pdf.text("پارامترهای ورودی •", 200, 72, null, null, "right");
    pdf.setTextColor(theme.black);

    if (!!mainInputClass) {
      pdf.autoTable({
        columns: ["شرح فیلد", "نام فیلد", "نوع فیلد"],
        body: [["کلاس", "inputModel", mainInputClass?.split("/")[3]]],
        margin: { top: 75 },
        bodyStyles: { valign: "top" },
        columnStyles: {
          0: { cellWidth: 50 },
          1: { cellWidth: 50 },
          2: { cellWidth: "auto" },
        },
        styles: {
          valign: "top",
          minCellHeight: 9,
          halign: "center",
          fontSize: 10,
          fontStyle: "Vazir",
          font: "Vazir",
          overflow: "linebreak",
        },
        theme: "striped",
        showHead: "everyPage",
      });
      !allClassesRef.includes(mainInputClass) &&
        generateClassProperties({
          pdf,
          classRef: mainInputClass,
          data,
          allClassesRef,
          setAllClassesRef,
        });
    }
  } else if (!!pathObject?.post?.parameters) {
    pdf.setTextColor(theme.blue);
    pdf.text(" های ورودی Query Params •", 200, 72, null, null, "right");
    const classesList = [];
    pdf.setTextColor(theme.black);

    const queryParams = pathObject?.post?.parameters.map((item) => {
      classesList.push(item?.schema?.$ref);
      return [item?.schema?.$ref.split("/")[3], item.name];
    });
    pdf.autoTable({
      columns: ["کلاس", "نام"],
      body: queryParams,
      bodyStyles: { valign: "top" },
      margin: { top: 10 },
      startY: 75,
      columnStyles: {
        0: { cellWidth: 50 },
        1: { cellWidth: "auto" },
      },
      styles: {
        minCellHeight: 9,
        halign: "center",
        valign: "top",
        fontSize: 10,
        fontStyle: "Vazir",
        font: "Vazir",
      },
      theme: "striped",
      showHead: "everyPage",
    });
    if (classesList.length !== 0) {
      classesList.map((item) => {
        !allClassesRef.includes(item) &&
          generateClassProperties({
            allClassesRef,
            setAllClassesRef,
            pdf,
            classRef: item,
            data,
          });
      });
    }
  } else if (
    !!pathObject[method].requestBody?.content["multipart/form-data"]?.encoding
  ) {
    generateFormData({
      allClassesRef,
      setAllClassesRef,
      pdf,
      encoding:
        pathObject[method].requestBody?.content["multipart/form-data"]?.schema
          ?.properties,
      data,
    });
  }

  generateResponse({
    allClassesRef,
    setAllClassesRef,
    pdf,
    pathObject,
    method,
    data,
  });
};

export { generatePdf, generateCover, generateIndex };
