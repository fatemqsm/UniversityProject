import { useState } from "react";

const useFormData = () => {
  const [newData, setNewData] = useState({});

  const handleChangeData = ({ name, value }) => {
    setNewData({
      ...newData,
      [name]: value,
    });
  };

  return [newData, setNewData, handleChangeData];
};

export default useFormData;
