import React from "react";

export const FormInput = ({
  label,
  value,
  onChange,
  placeholder,
  ...props
}) => (
  <div>
    <label className="text-xs text-gray-500 uppercase font-bold ml-1">
      {label}
    </label>
    <input
      className="w-full bg-black/50 border border-gray-700 text-white rounded-lg px-3 py-2 mt-1 focus:outline-none focus:border-purple-500 transition"
      value={value}
      onChange={onChange}
      placeholder={placeholder}
      {...props}
    />
  </div>
);
