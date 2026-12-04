import { useCallback, startTransition, useState, useEffect } from "react";
import { Link } from "react-router-dom";
import { connect } from "react-redux";

import { Container, Nav, Navbar, Offcanvas } from "react-bootstrap";
import { AsyncTypeahead } from "react-bootstrap-typeahead";

import icon from "@assets/images/arka.png";
import { Loading } from "@components";
import * as actionType from "@store/actions";
import ChangeServiceData from "./change-service/ChangeService";

// ==============================|| LAYOUT ||============================== //

const Layout = ({ children, actions, data, loading }) => {
  const [filterBy, setFilterBy] = useState();
  const [searchResult, setSearchResult] = useState([]);
  const [isLoading, setIsLoading] = useState(false);

  const liveSearch = (value) => {
    return !!data?.paths
      ? Object.keys(data?.paths).filter((key) =>
          key.toLowerCase().includes(value)
        )
      : [];
  };

  const handleSearch = useCallback(
    (value = "") => {
      setIsLoading(true);
      setFilterBy(value);
      startTransition(() => {
        setSearchResult(liveSearch(value?.toLowerCase()));
        setIsLoading(false);
      });
    },
    [filterBy]
  );

  useEffect(() => {
    actions.getData();
  }, []);

  return (
    <>
      <Navbar key="xxl" expand="xxl" className="bg-body-tertiary mb-3">
        <Container fluid>
          <Navbar.Brand href="#">
            <img className="navbar--logo" src={icon} alt="آرکا" />
          </Navbar.Brand>
          <Navbar.Toggle aria-controls={`offcanvasNavbar-expand-xxl`} />
          <Navbar.Offcanvas
            id={`offcanvasNavbar-expand-xxl`}
            aria-labelledby={`offcanvasNavbarLabel-expand-xxl`}
            placement="end"
          >
            <Offcanvas.Header closeButton>
              <Offcanvas.Title id={`offcanvasNavbarLabel-expand-xxl`}>
                Arka
              </Offcanvas.Title>
            </Offcanvas.Header>
            <Offcanvas.Body>
              <Nav className="justify-content-end flex-grow-1 pe-3">
                <ChangeServiceData />
                <Link to="/">خانه</Link>
                <AsyncTypeahead
                  className="justify-content-end pe-10 "
                  id="async-example"
                  isLoading={isLoading}
                  labelKey="login"
                  minLength={3}
                  onSearch={handleSearch}
                  options={searchResult}
                  placeholder="جستجو"
                  renderMenuItemChildren={(option) => (
                    <Link to={option}>{option}</Link>
                  )}
                />
              </Nav>
            </Offcanvas.Body>
          </Navbar.Offcanvas>
        </Container>
      </Navbar>
      {!!data?.paths ? children : <></>}
      {loading && <Loading />}
    </>
  );
};

const mapStateToProps = (state) => {
  return {
    data: state.getData.data,
    loading: state.getLoading.loading,
  };
};

const mapDispatchToProps = (dispatch) => ({
  actions: {
    getData: () => {
      dispatch(actionType.getData());
    },
  },
});

export default connect(mapStateToProps, mapDispatchToProps)(Layout);
