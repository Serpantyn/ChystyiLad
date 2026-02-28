import React from "react";
import { Settings, Copy, Check } from "lucide-react";

export const TabViewerToolbar = ({ tuning, copied, onCopy }) => (
  <div className="bg-black/40 p-4 flex justify-between items-center border-b border-gray-800 backdrop-blur-sm">
    <div className="flex items-center gap-3">
      <div className="p-2 bg-gray-800 rounded-lg text-gray-400">
        <Settings size={18} />
      </div>
      <span className="font-mono text-sm text-gray-300">
        Tuning: <span className="text-green-400 font-bold ml-1">{tuning}</span>
      </span>
    </div>

    <button
      onClick={onCopy}
      className="group flex items-center gap-2 text-xs font-bold uppercase tracking-wider bg-gray-800 hover:bg-gray-700 px-4 py-2 rounded-lg transition border border-gray-700 hover:border-gray-600 text-gray-300"
    >
      {copied ? (
        <Check size={14} className="text-green-400" />
      ) : (
        <Copy size={14} className="group-hover:text-white" />
      )}
      <span className={copied ? "text-green-400" : ""}>
        {copied ? "Copied" : "Copy Tab"}
      </span>
    </button>
  </div>
);
