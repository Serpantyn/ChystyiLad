import React from "react";

export const TabContent = ({ content }) => (
  <div className="p-8 overflow-x-auto bg-[#0a0a0a] min-h-[400px]">
    <pre className="font-mono text-green-500 text-lg leading-relaxed whitespace-pre selection:bg-green-900 selection:text-white">
      {content}
    </pre>
  </div>
);
