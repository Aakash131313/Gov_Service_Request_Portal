import { useEffect, useMemo, useState } from "react";
import { apiClient } from "./api/client";
import { ErrorBanner } from "./components/ErrorBanner";
import { RequestDetailPage } from "./pages/RequestDetailPage";
import { RequestListPage } from "./pages/RequestListPage";
import { RequestSubmissionPage } from "./pages/RequestSubmissionPage";
import { StaffDashboardPage } from "./pages/StaffDashboardPage";

type Route = "submit" | "requests" | "staff" | "detail";

function parseRoute(hash: string): { route: Route; requestId?: number } {
  const normalized = hash.replace(/^#\/?/, "");
  const [route, id] = normalized.split("/");

  if (route === "requests" && id) {
    return { route: "detail", requestId: Number(id) };
  }

  if (route === "requests" || route === "staff" || route === "submit") {
    return { route };
  }

  return { route: "staff" };
}

function App() {
  const [locationHash, setLocationHash] = useState(window.location.hash);
  const [healthStatus, setHealthStatus] = useState("Checking API");

  useEffect(() => {
    const onHashChange = () => setLocationHash(window.location.hash);
    window.addEventListener("hashchange", onHashChange);
    return () => window.removeEventListener("hashchange", onHashChange);
  }, []);

  useEffect(() => {
    apiClient
      .healthCheck()
      .then((health) => setHealthStatus(health.status))
      .catch(() => setHealthStatus("API unavailable"));
  }, []);

  const parsedRoute = useMemo(() => parseRoute(locationHash), [locationHash]);

  function navigate(route: string) {
    window.location.hash = route;
  }

  return (
    <div className="app-shell">
      <aside className="sidebar">
        <div className="brand">
          <span>GSRP</span>
          <strong>Gov Service Request Portal</strong>
        </div>
        <nav>
          <button className={parsedRoute.route === "staff" ? "active" : ""} onClick={() => navigate("/staff")}>
            Staff Dashboard
          </button>
          <button className={parsedRoute.route === "requests" || parsedRoute.route === "detail" ? "active" : ""} onClick={() => navigate("/requests")}>
            Request List
          </button>
          <button className={parsedRoute.route === "submit" ? "active" : ""} onClick={() => navigate("/submit")}>
            Submit Request
          </button>
        </nav>
        <div className={`health-pill ${healthStatus === "Healthy" ? "healthy" : ""}`}>{healthStatus}</div>
      </aside>
      <main className="content">
        {parsedRoute.route === "staff" && <StaffDashboardPage onSelectRequest={(id) => navigate(`/requests/${id}`)} />}
        {parsedRoute.route === "requests" && <RequestListPage onSelectRequest={(id) => navigate(`/requests/${id}`)} />}
        {parsedRoute.route === "submit" && <RequestSubmissionPage />}
        {parsedRoute.route === "detail" && parsedRoute.requestId && (
          <RequestDetailPage requestId={parsedRoute.requestId} onBack={() => navigate("/requests")} onDeleted={() => navigate("/requests")} />
        )}
        {parsedRoute.route === "detail" && !parsedRoute.requestId && <ErrorBanner message="Invalid request id." />}
      </main>
    </div>
  );
}

export default App;
