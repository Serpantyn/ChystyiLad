import React from "react";
import { Link, useNavigate } from "react-router-dom";
import { useAuth } from "../../context/AuthContext";
import icon from "/icon.png";

export default function Navbar() {
  const { user, logout } = useAuth();
  const navigate = useNavigate();

  const handleLogout = () => {
    logout();
    navigate("/");
  };

  return (
    <nav className="bg-black/80 backdrop-blur-sm border-b border-white/10 p-4 sticky top-0 z-50">
      <div className="container mx-auto px-8 md:px-12 lg:px-24 flex justify-between items-center">
        <Link
          to="/"
          className="text-2xl font-bold text-white hover:text-purple-400 transition flex items-center gap-2 group"
        >
          <span className="text-3xl group-hover:scale-110 transition-transform">
            <img src={icon} alt="Logo" className="w-6 h-9" />
          </span>
          <span
            style={{ fontFamily: "'Oswald', sans-serif", letterSpacing: "1px" }}
          >
            CHYSTYI LAD
          </span>
        </Link>

        <div className="flex items-center gap-6">
          {user ? (
            <>
              <Link
                to="/profile"
                className="flex items-center gap-2 text-gray-300 hover:text-white transition group"
              >
                <img
                  src={`https://ui-avatars.com/api/?name=${user.username}&background=7c3aed&color=fff`}
                  alt=""
                  className="w-8 h-8 rounded-full border border-gray-600 group-hover:border-purple-500 transition"
                />
                <span className="font-bold hidden sm:block">
                  {user.username}
                </span>
              </Link>

              <Link to="/create-tab" className="hidden sm:block">
                <button className="bg-purple-600 hover:bg-purple-700 text-white px-4 py-2 rounded-full text-sm font-bold transition shadow-[0_0_15px_rgba(124,58,237,0.3)] hover:shadow-[0_0_20px_rgba(124,58,237,0.5)]">
                  + Create Tab
                </button>
              </Link>

              <button
                onClick={handleLogout}
                className="text-gray-400 hover:text-white transition text-sm font-medium"
              >
                Log Out
              </button>
            </>
          ) : (
            <>
              <Link
                to="/login"
                className="text-gray-300 hover:text-white transition font-medium text-sm uppercase tracking-wide"
              >
                Sign In
              </Link>
              <Link to="/register">
                <button className="bg-white text-black hover:bg-purple-500 hover:text-white font-bold py-2 px-6 rounded-full transition duration-300 text-sm uppercase tracking-wide">
                  Join
                </button>
              </Link>
            </>
          )}
        </div>
      </div>
    </nav>
  );
}
