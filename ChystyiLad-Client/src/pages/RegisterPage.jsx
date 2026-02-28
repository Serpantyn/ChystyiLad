import React, { useState } from "react";
import { useAuth } from "../context/AuthContext";
import { useNavigate, Link } from "react-router-dom";
import { Input } from "../components/shared/Input";
import { Button } from "../components/shared/Button";

export default function RegisterPage() {
  const navigate = useNavigate();
  const { register } = useAuth();
  const [error, setError] = useState("");

  const [formData, setFormData] = useState({
    username: "",
    name: "",
    email: "",
    password: "",
  });

  const handleSubmit = async (e) => {
    e.preventDefault();
    setError("");

    try {
      await register(
        formData.username,
        formData.email,
        formData.password,
        formData.name,
        1
      );
      alert("Registration successful! Please login.");
      navigate("/login");
    } catch (err) {
      console.error(err);
      setError("Registration failed. Username or email might be taken.");
    }
  };

  return (
    <div className="flex justify-center items-center min-h-screen bg-black relative overflow-hidden py-10">
      <div className="absolute top-[-10%] right-[-10%] w-[500px] h-[500px] bg-purple-600/20 rounded-full blur-[120px] pointer-events-none" />
      <div className="absolute bottom-[-10%] left-[-10%] w-[500px] h-[500px] bg-blue-600/20 rounded-full blur-[120px] pointer-events-none" />
      <form
        onSubmit={handleSubmit}
        className="relative z-10 bg-gray-900/80 backdrop-blur-md p-10 rounded-2xl shadow-2xl w-full max-w-md border border-gray-800 ring-1 ring-white/5"
      >
        <h2
          className="text-4xl font-bold text-white mb-2 text-center uppercase tracking-wide"
          style={{ fontFamily: "'Oswald', sans-serif" }}
        >
          Join the Cult
        </h2>
        <p className="text-gray-400 text-center mb-8 text-sm">
          Create your account to start shredding
        </p>

        {error && (
          <div className="bg-red-500/10 border border-red-500/50 text-red-400 p-3 rounded-lg mb-6 text-center text-sm font-medium animate-in fade-in slide-in-from-top-1">
            {error}
          </div>
        )}

        <div className="space-y-4">
          <Input
            label="Username (Login)"
            value={formData.username}
            onChange={(e) =>
              setFormData({ ...formData, username: e.target.value })
            }
            required
            placeholder="rockstar123"
          />

          <Input
            label="Display Name"
            value={formData.name}
            onChange={(e) => setFormData({ ...formData, name: e.target.value })}
            required
            placeholder="John Doe"
          />

          <Input
            label="Email Address"
            type="email"
            value={formData.email}
            onChange={(e) =>
              setFormData({ ...formData, email: e.target.value })
            }
            required
            placeholder="name@example.com"
          />

          <Input
            label="Password"
            type="password"
            value={formData.password}
            onChange={(e) =>
              setFormData({ ...formData, password: e.target.value })
            }
            required
            placeholder="••••••••"
          />
        </div>

        <div className="mt-8">
          <Button
            type="submit"
            className="w-full py-3 text-lg font-bold uppercase tracking-wider bg-purple-600 hover:bg-purple-700 shadow-lg shadow-purple-900/30 text-white"
          >
            Create Account
          </Button>
        </div>

        <div className="mt-6 text-center">
          <Link
            to="/login"
            className="text-gray-400 hover:text-white text-sm transition-colors"
          >
            Already have an account?{" "}
            <span className="font-bold text-purple-400 hover:underline">
              Sign In
            </span>
          </Link>
        </div>
      </form>
    </div>
  );
}
