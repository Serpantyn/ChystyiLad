import React from "react";

export const InfoBadge = ({ icon: Icon, children, variant = "default" }) => {
  const variants = {
    default: "bg-black/40 border-gray-700/50 text-gray-300",
    highlight: "bg-yellow-500/10 border-yellow-500/20 text-yellow-500",
  };

  return (
    <div
      className={`flex items-center gap-2 px-4 py-2 rounded-lg border ${variants[variant]}`}
    >
      {Icon && (
        <Icon
          size={16}
          className={variant === "highlight" ? "" : "text-blue-400"}
        />
      )}
      <span
        className={
          variant === "highlight" ? "uppercase tracking-wider text-xs" : ""
        }
      >
        {children}
      </span>
    </div>
  );
};
