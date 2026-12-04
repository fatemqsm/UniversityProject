import "@sass/style.scss";

import { BrowserRouter } from "react-router-dom";
import { connect } from "react-redux";

// routing
import Routes from "@routes";

// project imports
import Layout from "@layout/Layout";

const App = ({ data }) => {
  return (
    <BrowserRouter basename="/NTSWDocumentation">
      <Layout>
        <Routes data={data} />
      </Layout>
    </BrowserRouter>
  );
};
const mapStateToProps = (state) => {
  return {
    data: state.getData.data,
  };
};
export default connect(mapStateToProps)(App);
