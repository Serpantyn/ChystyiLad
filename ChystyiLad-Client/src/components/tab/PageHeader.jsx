import React from "react";
import { Settings, Plus } from "lucide-react";

export const PageHeader = ({ isEditMode }) => (
  <div className="flex justify-between items-center mb-8">
    <h1
      className="text-3xl font-bold uppercase tracking-wide flex items-center gap-3"
      style={{ fontFamily: "'Oswald', sans-serif" }}
    >
      {isEditMode ? (
        <Settings className="text-purple-500" />
      ) : (
        <Plus className="text-purple-500" />
      )}
      {isEditMode ? "Edit Tabulature" : "Create New Tab"}
    </h1>
  </div>
);
