import { TextField } from "@mui/material";

const TextFieldComponent = ({
  helperText,
  defaultValue,
  label,
  onChange,
  name,
}) => {
  const handleChangeData = (event) => {
    const { value } = event.target;
    onChange({ name, value });
  };

  return (
    <TextField
      label={label}
      id="outlined-size-small"
      value={defaultValue}
      defaultValue={defaultValue}
      size="small"
      helperText={helperText}
      onChange={handleChangeData}
    />
  );
};

export default TextFieldComponent;
