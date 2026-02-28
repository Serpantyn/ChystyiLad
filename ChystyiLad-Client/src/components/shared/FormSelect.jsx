import React from "react";

export const FormSelect = ({
  label,
  value,
  onChange,
  options,
  optionKey = "id",
  labelKey = "name",
}) => (
  <div>
    <label className="text-xs text-gray-500 uppercase font-bold ml-1">
      {label}
    </label>
    <select
      className="w-full bg-black/50 border border-gray-700 text-white rounded-lg px-3 py-2 mt-1 focus:outline-none focus:border-purple-500 appearance-none cursor-pointer"
      value={value}
      onChange={onChange}
    >
      {options.map((option) => (
        <option key={option[optionKey]} value={option[optionKey]}>
          {option[labelKey]}
        </option>
      ))}
    </select>
  </div>
);
