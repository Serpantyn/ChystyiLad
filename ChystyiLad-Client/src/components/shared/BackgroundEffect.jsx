import React from "react";

export const BackgroundEffect = ({
  color = "purple",
  position = "top-right",
}) => {
  const positions = {
    "top-right": "top-0 right-0",
    "top-left": "top-[-10%] right-[10%]",
  };

  const colors = {
    purple: "bg-purple-900/10",
    green: "bg-green-500/5",
  };

  return (
    <div
      className={`absolute ${positions[position]} w-[600px] h-[600px] ${colors[color]} rounded-full blur-[120px] pointer-events-none`}
    />
  );
};
