const Loading = () => {
  return (
    <>
      <div
        className="spinner-border"
        style={{ width: "3rem", height: "3rem" }}
        role="status"
      >
        <span className="sr-only"></span>
      </div>
    </>
  );
};
export default Loading;
