const getAllControllers = ({ data = {} }) => {
  const controllersObject = {};
  let controllersList = [];
  if (!!data?.paths) {
    const CONTROLER_INDEX = Number(process.env.REACT_APP_CONTROLER_INDEX);

    Object.keys(data?.paths).forEach((key) => {
      const splitKey = key.split("/")[CONTROLER_INDEX];
      controllersObject[splitKey] = !!controllersObject[splitKey]
        ? { ...controllersObject[splitKey], [key]: data?.paths[key] }
        : { [key]: data?.paths[key] };
    });
    controllersList = Object.keys(controllersObject);
  }

  return { controllersObject, controllersList };
};

export default getAllControllers;
