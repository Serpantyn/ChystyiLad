import React from "react";
import { Plus, Trash2 } from "lucide-react";

export const EditorToolbar = ({ onAddMeasure, onClear }) => (
  <div className="bg-black/40 border-b border-gray-800 p-3 flex gap-3 items-center">
    <div className="flex gap-2">
      <button
        onClick={onAddMeasure}
        className="flex items-center gap-2 px-4 py-2 bg-gray-800 hover:bg-gray-700 text-white text-xs font-bold uppercase rounded-lg transition border border-gray-700"
      >
        <Plus size={14} /> Add Measures
      </button>
      <button
        onClick={onClear}
        className="flex items-center gap-2 px-4 py-2 bg-red-900/10 hover:bg-red-900/30 text-red-400 text-xs font-bold uppercase rounded-lg transition border border-red-900/20"
      >
        <Trash2 size={14} /> Clear
      </button>
    </div>
    <div className="ml-auto text-xs text-gray-500 font-mono hidden md:block">
      Use dashes (-) for silence. Each line is a string.
    </div>
  </div>
);
