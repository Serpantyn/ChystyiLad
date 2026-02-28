import React from "react";
import { useAuth } from "../context/AuthContext";
import HeroSection from "../components/home/HeroSection";
import AboutSection from "../components/home/AboutSection";
import Feed from "../components/home/Feed";

export default function HomePage() {
  const { user } = useAuth();

  return (
    <div className="min-h-screen bg-black text-white pb-20">
      {!user && (
        <>
          <HeroSection />
          <AboutSection />
        </>
      )}
      <Feed />
    </div>
  );
}
