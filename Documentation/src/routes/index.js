import { useRoutes } from "react-router-dom";

// routes
import MainRoutes from "@routes/MainRoutes";
import DetailsRoutes from "@routes/DetailsRoutes";

// ==============================|| ROUTING RENDER ||============================== //

export default function ThemeRoutes({ data }) {
  const dynamicRoutes = DetailsRoutes({ data });
  return useRoutes([MainRoutes, dynamicRoutes]);
}
