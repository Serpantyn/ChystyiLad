import { Routes, Route, Navigate, Outlet } from "react-router-dom";
import Navbar from "./components/shared/Navbar";
import LoginPage from "./pages/LoginPage";
import RegisterPage from "./pages/RegisterPage";
import HomePage from "./pages/HomePage";
import ProfilePage from "./pages/ProfilePage";
import CreateTabPage from "./pages/CreateTabPage";
import TabDetailsPage from "./pages/TabDetailsPage";
import { useAuth } from "./context/AuthContext";

const PrivateRoute = () => {
  const { user, loading } = useAuth();

  if (loading)
    return <div className="text-white text-center mt-20">Loading...</div>;

  return user ? <Outlet /> : <Navigate to="/login" />;
};

function App() {
  return (
    <div className="min-h-screen bg-black text-white font-sans">
      <Navbar />
      <Routes>
        <Route path="/" element={<HomePage />} />
        <Route path="/login" element={<LoginPage />} />
        <Route path="/register" element={<RegisterPage />} />

        <Route element={<PrivateRoute />}>
          <Route path="/profile" element={<ProfilePage />} />
          <Route path="/create-tab" element={<CreateTabPage />} />
          <Route path="/edit-tab/:id" element={<CreateTabPage />} />
          <Route path="/tab/:id" element={<TabDetailsPage />} />
        </Route>
      </Routes>
    </div>
  );
}

export default App;
