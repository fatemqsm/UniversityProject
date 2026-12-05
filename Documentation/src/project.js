import { createContext, useContext } from "react";

const defaults = { name: "مستندات API", institution: {}, document: {} };

export const ProjectContext = createContext(defaults);
export const useProject = () => useContext(ProjectContext);

export async function loadProject() {
  try {
    const response = await fetch(`${process.env.PUBLIC_URL}/project.json`, { cache: "no-cache" });
    if (!response.ok) return defaults;
    const project = await response.json();
    if (!project || typeof project !== "object" || Array.isArray(project)) return defaults;
    return {
      ...defaults,
      ...project,
      name: project.name || project.title || defaults.name,
      institution: project.institution ?? {},
      document: project.document ?? {},
    };
  } catch {
    return defaults;
  }
}
