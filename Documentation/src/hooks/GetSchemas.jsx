const getSchemas = ({ data, ref }) => {
  const splited = ref?.split("/");
  return data?.[splited?.[1]]?.[splited?.[2]]?.[splited?.[3]];
};

export default getSchemas;
