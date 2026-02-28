import React from "react";
import { motion } from "framer-motion";
import { Edit3, Users, Zap } from "lucide-react";

const features = [
  {
    icon: <Edit3 size={32} />,
    title: "Create Pro Tabs",
    description:
      "Our powerful editor lets you write tabs quickly. Standard tuning, Drop D, or anything in between. It's built for guitarists, by guitarists.",
  },
  {
    icon: <Users size={32} />,
    title: "Join the Cult",
    description:
      "Connect with other musicians. Share your riffs, get feedback, and find inspiration in a community that speaks your language.",
  },
  {
    icon: <Zap size={32} />,
    title: "Level Up",
    description:
      "Track your progress, build your portfolio, and become the legend you were meant to be. Your sound starts here.",
  },
];

export default function AboutSection() {
  return (
    <section
      className="relative bg-black py-24 px-6 border-b border-gray-900 overflow-hidden"
      style={{
        backgroundImage: "url('/about-background.png')",
        backgroundSize: "cover",
        backgroundPosition: "center",
      }}
    >
      <div className="absolute inset-0 z-10 bg-gradient-to-r from-transparent via-black/40 to-black" />
      <div className="absolute top-[20%] left-[-10%] w-[400px] h-[400px] bg-blue-900/20 rounded-full blur-[100px] pointer-events-none z-0" />
      <div className="absolute bottom-[20%] right-[-10%] w-[400px] h-[400px] bg-purple-900/20 rounded-full blur-[100px] pointer-events-none z-0" />

      <div className="container mx-auto max-w-6xl relative z-10">
        <div className="text-center mb-16">
          <motion.h2
            initial={{ opacity: 0, y: 20 }}
            whileInView={{ opacity: 1, y: 0 }}
            transition={{ duration: 0.6 }}
            viewport={{ once: true }}
            className="text-4xl md:text-5xl font-bold text-white uppercase tracking-wide mb-4"
            style={{ fontFamily: "'Oswald', sans-serif" }}
          >
            Why <span className="text-purple-500">Chystyi Lad</span>?
          </motion.h2>
          <motion.p
            initial={{ opacity: 0 }}
            whileInView={{ opacity: 1 }}
            transition={{ delay: 0.2, duration: 0.6 }}
            viewport={{ once: true }}
            className="text-gray-300 text-lg max-w-2xl mx-auto font-light"
          >
            More than just a tab archive. It's a forge for your creativity.
          </motion.p>
        </div>

        <div className="grid grid-cols-1 md:grid-cols-3 gap-8">
          {features.map((feature, index) => (
            <motion.div
              key={index}
              initial={{ opacity: 0, y: 30 }}
              whileInView={{ opacity: 1, y: 0 }}
              transition={{ delay: index * 0.2, duration: 0.5 }}
              viewport={{ once: true }}
              className="bg-black/40 backdrop-blur-md border border-gray-800 p-8 rounded-2xl hover:border-purple-500/30 hover:bg-black/60 transition-all duration-300 group hover:-translate-y-2 shadow-xl"
            >
              <div className="bg-gray-900 w-16 h-16 rounded-xl flex items-center justify-center text-purple-500 mb-6 group-hover:scale-110 group-hover:text-white group-hover:bg-purple-600 transition-all duration-300 shadow-lg shadow-purple-900/10">
                {feature.icon}
              </div>
              <h3
                className="text-2xl font-bold text-white mb-3 uppercase tracking-wider group-hover:text-purple-400 transition-colors"
                style={{ fontFamily: "'Oswald', sans-serif" }}
              >
                {feature.title}
              </h3>
              <p className="text-gray-400 leading-relaxed group-hover:text-gray-300 transition-colors">
                {feature.description}
              </p>
            </motion.div>
          ))}
        </div>
      </div>
    </section>
  );
}
