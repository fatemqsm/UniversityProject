const { alias } = require("react-app-rewire-alias");

module.exports = function override(config) {
  alias({
    "@": "src",
    "@assets": "src/assets",
    "@components": "src/components",
    "@containers": "src/containers",
    "@hooks": "src/hooks",
    "@layout": "src/layout",
    "@pages": "src/pages",
    "@routes": "src/routes",
    "@sass": "src/sass",
    "@services": "src/services",
    "@store": "src/store",
    "@server": "src/server",
  })(config);

  return config;
};
