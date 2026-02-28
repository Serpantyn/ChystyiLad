import React from "react";

export const TabEditor = ({ content, onChange }) => (
  <div className="flex-grow bg-[#0a0a0a] relative">
    <textarea
      className="w-full h-full bg-transparent text-green-500 font-mono text-lg p-6 outline-none resize-none leading-relaxed whitespace-pre custom-scrollbar"
      spellCheck={false}
      value={content}
      onChange={onChange}
      style={{
        fontFamily: '"Roboto Mono", "Courier New", monospace',
        lineHeight: "1.5",
      }}
    />
  </div>
);
