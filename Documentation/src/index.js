import React from "react";
import ReactDOM from "react-dom/client";
import App from "@/App";
import reportWebVitals from "@/reportWebVitals";
import { Provider } from "react-redux";
import { store } from "@store/store";
import { loadProject, ProjectContext } from "./project";

const root = ReactDOM.createRoot(document.getElementById("root"));

loadProject().then((project) => {
  document.title = project.title || project.name;
  if (project.description) {
    document.querySelector('meta[name="description"]')?.setAttribute("content", project.description);
  }
  root.render(
    <React.StrictMode>
      <Provider store={store}>
        <ProjectContext.Provider value={project}>
          <App />
        </ProjectContext.Provider>
      </Provider>
    </React.StrictMode>
  );
});

reportWebVitals();
