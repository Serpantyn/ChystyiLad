import React from "react";
import { Edit, Trash2, User, Calendar, Music } from "lucide-react";
import { InfoBadge } from "../shared/InfoBadge";

export const TabHeader = ({ tab, isAuthor, onEdit, onDelete }) => (
  <div className="bg-gray-900/80 backdrop-blur border border-gray-800 rounded-2xl p-8 mb-8 shadow-2xl relative overflow-hidden">
    <div className="absolute top-0 left-0 w-full h-1 bg-gradient-to-r from-green-500 to-blue-500" />

    <div className="flex flex-col md:flex-row justify-between items-start gap-4">
      <div className="space-y-4">
        <div>
          <h1
            className="text-4xl font-bold text-white mb-2 uppercase tracking-wide"
            style={{ fontFamily: "'Oswald', sans-serif" }}
          >
            {tab.title}
          </h1>
          <p className="text-xl text-gray-400 font-light">
            {tab.description || "No description provided"}
          </p>
        </div>

        <div className="flex flex-wrap gap-3 text-sm font-medium">
          <InfoBadge icon={User}>@{tab.authorUsername}</InfoBadge>
          <InfoBadge icon={Calendar}>
            {new Date(tab.createdAt).toLocaleDateString()}
          </InfoBadge>
          <InfoBadge icon={Music}>
            <span className="text-yellow-500">{tab.instrumentName}</span>
          </InfoBadge>
          <InfoBadge variant="highlight">{tab.difficultyLevelName}</InfoBadge>
        </div>
      </div>

      {isAuthor && (
        <div className="flex gap-3">
          <button
            onClick={onEdit}
            className="flex items-center gap-2 px-4 py-2 bg-blue-600 hover:bg-blue-700 rounded-lg transition text-white font-bold text-sm shadow-lg shadow-blue-900/20"
          >
            <Edit size={18} /> Edit
          </button>
          <button
            onClick={onDelete}
            className="flex items-center gap-2 px-4 py-2 bg-red-500/10 hover:bg-red-500/20 text-red-400 border border-red-500/20 rounded-lg transition font-bold text-sm"
          >
            <Trash2 size={18} /> Delete
          </button>
        </div>
      )}
    </div>
  </div>
);
