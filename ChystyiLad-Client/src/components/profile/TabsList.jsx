import React from "react";
import { Link } from "react-router-dom";
import { Edit, Trash2 } from "lucide-react";

export default function TabsList({ tabs, onDelete }) {
  return (
    <div className="mb-12">
      <div className="flex items-center justify-between mb-6 pb-2 border-b border-gray-800">
        <h2
          className="text-2xl font-bold text-white flex items-center gap-2"
          style={{ fontFamily: "'Oswald', sans-serif" }}
        >
          <span className="text-purple-500">My</span> Tabs
        </h2>
        <Link
          to="/create-tab"
          className="bg-purple-600 hover:bg-purple-700 text-white px-4 py-2 rounded-lg text-xs font-bold uppercase tracking-wider transition shadow-lg shadow-purple-900/20"
        >
          + New Tab
        </Link>
      </div>

      {tabs.length > 0 ? (
        <div className="grid gap-4">
          {tabs.map((tab) => (
            <div
              key={tab.id}
              className="bg-gray-900 border border-gray-800 p-5 rounded-xl flex justify-between items-center transition hover:border-purple-500/30 hover:bg-gray-900/80 group"
            >
              <div>
                <Link
                  to={`/tab/${tab.id}`}
                  className="text-lg font-bold text-white hover:text-purple-400 transition mb-1 block"
                >
                  {tab.title}
                </Link>
                <div className="flex items-center gap-2 text-xs text-gray-500 uppercase tracking-wide">
                  <span className="bg-gray-800 px-2 py-0.5 rounded text-gray-400 border border-gray-700">
                    {tab.instrumentName}
                  </span>
                  <span className="text-purple-500 font-bold">
                    {tab.difficultyLevelName}
                  </span>
                  <span>• {new Date(tab.createdAt).toLocaleDateString()}</span>
                </div>
              </div>

              <div className="flex gap-2 opacity-50 group-hover:opacity-100 transition">
                <Link
                  to={`/edit-tab/${tab.id}`}
                  className="p-2 text-gray-400 hover:text-white hover:bg-gray-800 rounded-lg transition"
                >
                  <Edit size={18} />
                </Link>
                <button
                  onClick={() => onDelete(tab.id)}
                  className="p-2 text-gray-400 hover:text-red-500 hover:bg-red-500/10 rounded-lg transition"
                >
                  <Trash2 size={18} />
                </button>
              </div>
            </div>
          ))}
        </div>
      ) : (
        <div className="text-center py-12 bg-gray-900/30 rounded-xl border border-dashed border-gray-800">
          <p className="text-gray-500 text-sm">
            You haven't created any tabs yet.
          </p>
        </div>
      )}
    </div>
  );
}
