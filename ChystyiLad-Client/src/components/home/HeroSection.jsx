import React from "react";
import { Link } from "react-router-dom";
import { motion } from "framer-motion";
import { ArrowRight } from "lucide-react";

export default function HeroSection() {
  return (
    <div className="relative w-full h-[100dvh] flex items-center overflow-hidden bg-black">
      <div
        className="absolute inset-0 z-0"
        style={{
          backgroundImage: "url('/main-background.png')",
          backgroundSize: "auto 100%",
          backgroundPosition: "left center",
          backgroundRepeat: "no-repeat",
        }}
      />

      <div className="absolute inset-0 z-10 bg-gradient-to-r from-transparent via-black/40 to-black" />

      <div className="relative z-20 container mx-auto px-6 flex justify-center md:justify-end h-full items-center">
        <div className="max-w-2xl text-center md:text-right mt-10 md:mt-0 md:pr-24 lg:pr-32 cursor-default select-none">
          <motion.div
            initial={{ opacity: 0, x: 50 }}
            animate={{ opacity: 1, x: 0 }}
            transition={{ duration: 0.8, ease: "easeOut" }}
          >
            <h2 className="text-purple-400 font-bold tracking-[0.3em] text-sm md:text-base mb-4 uppercase text-shadow-sm">
              Premium Guitar Community
            </h2>

            <h1
              className="text-5xl md:text-7xl lg:text-8xl font-extrabold text-white mb-6 uppercase tracking-tighter leading-none"
              style={{ fontFamily: "'Oswald', sans-serif" }}
            >
              Find Your <br />
              <span className="text-transparent bg-clip-text bg-gradient-to-r from-purple-400 to-blue-500 filter drop-shadow-[0_0_10px_rgba(168,85,247,0.5)]">
                Unique Sound
              </span>
            </h1>
          </motion.div>

          <motion.p
            initial={{ opacity: 0 }}
            animate={{ opacity: 1 }}
            transition={{ delay: 0.4, duration: 0.8 }}
            className="text-gray-300 text-lg md:text-xl mb-10 leading-relaxed font-light ml-auto"
          >
            Join the elite circle of musicians. Create professional tabs,{" "}
            <br className="hidden md:block" />
            share your riffs, and dominate the stage.
          </motion.p>

          <motion.div
            initial={{ opacity: 0, scale: 0.8 }}
            animate={{ opacity: 1, scale: 1 }}
            transition={{ delay: 0.6, duration: 0.5 }}
            className="flex justify-center md:justify-end"
          >
            <Link to="/register">
              <button className="group relative px-10 py-4 bg-white text-black font-bold text-lg uppercase tracking-wider rounded-full transition-all duration-300 hover:bg-purple-500 hover:text-white hover:shadow-[0_0_40px_rgba(168,85,247,0.6)] hover:scale-105 active:scale-95 flex items-center gap-3 cursor-pointer">
                Start Playing Now
                <div className="bg-black text-white rounded-full p-1 group-hover:bg-white group-hover:text-purple-500 transition-colors">
                  <ArrowRight size={16} />
                </div>
              </button>
            </Link>
          </motion.div>
        </div>
      </div>
    </div>
  );
}
