// Keep POST first for the existing PDF export when a path has multiple operations.
const httpMethods = ["post", "get", "put", "patch", "delete", "head", "options", "trace"];

export const getEndpointMethods = (operations) =>
  httpMethods.filter((method) => operations?.[method]);
