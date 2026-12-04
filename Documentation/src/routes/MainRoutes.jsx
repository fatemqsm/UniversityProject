import { lazy } from "react";

// project imports
import { Loadable } from "@components";

// routing
const Home = Loadable(lazy(() => import("@pages/home/Home")));
const NotFound = Loadable(lazy(() => import("@pages/NotFound")));

// ==============================|| MAIN ROUTING ||============================== //

const MainRoutes = {
  path: "/",
  children: [
    {
      path: "/",
      element: <Home />,
    },
    {
      path: "*",
      element: <NotFound />,
    },
  ],
};

export default MainRoutes;
