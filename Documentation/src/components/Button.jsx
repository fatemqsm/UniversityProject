import { Button } from "react-bootstrap";

// project imports
import { Loading } from "@components";

const ButtonComponent = ({
  children,
  size = "lg",
  variant = "outline-info",
  onClick = () => {},
  loading,
}) => {
  return (
    <Button variant={variant} size={size} onClick={onClick}>
      {loading ? <Loading /> : children}
    </Button>
  );
};
export default ButtonComponent;
