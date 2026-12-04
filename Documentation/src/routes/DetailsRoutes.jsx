import { lazy } from "react";

// project imports
import { Loadable } from "@components";

// routing
const Details = Loadable(lazy(() => import("@pages/details/Details")));

// ==============================|| DETAILS ROUTING ||============================== //

const getChildern = ({ data }) => {
  return !!data?.paths
    ? Object.keys(data?.paths).map((path, index) => ({
        path,
        element: <Details key={index} />,
      }))
    : [];
};

const DetailsRoutes = ({ data }) => {
  return {
    path: "/",
    children: [...getChildern({ data })],
  };
};

export default DetailsRoutes;
