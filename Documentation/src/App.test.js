import { render, screen } from "@testing-library/react";
import { MemoryRouter } from "react-router-dom";
import ProjectBrand from "./components/ProjectBrand";
import { ProjectContext } from "./project";

test("updates the project identity from configuration", () => {
  const identity = (name, institution) => (
    <MemoryRouter future={{ v7_startTransition: true, v7_relativeSplatPath: true }}>
      <ProjectContext.Provider value={{ name, institution: { name: institution } }}>
        <ProjectBrand />
      </ProjectContext.Provider>
    </MemoryRouter>
  );

  const { rerender } = render(identity("API Guide", "Example University"));
  expect(screen.getByRole("link", { name: /API Guide Example University/ })).toHaveAttribute("href", "/");

  rerender(identity("Service Reference", "Example Institute"));
  expect(screen.getByRole("link", { name: /Service Reference Example Institute/ })).toBeInTheDocument();
  expect(screen.queryByText("Example University")).toBeNull();
});
