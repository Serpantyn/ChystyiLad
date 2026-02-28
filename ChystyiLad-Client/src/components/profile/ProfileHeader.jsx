import React, { useState } from "react";
import { Music } from "lucide-react";

export default function ProfileHeader({ profile, skillLevels, onSave }) {
  const [isEditing, setIsEditing] = useState(false);
  const [editForm, setEditForm] = useState({
    name: profile.name,
    bio: profile.bio || "",
    skillLevelId:
      skillLevels.find((s) => s.skillLevelName === profile.skillLevelName)
        ?.id || 1,
  });

  const handleSave = async () => {
    await onSave(editForm);
    setIsEditing(false);
  };

  return (
    <div className="bg-gray-900/80 backdrop-blur-md rounded-2xl p-8 border border-gray-800 shadow-2xl mb-8 flex flex-col md:flex-row gap-8 items-start relative overflow-hidden group">
      <div className="absolute top-0 left-0 w-full h-1 bg-gradient-to-r from-purple-500 to-blue-500" />

      <div className="flex-shrink-0 relative">
        <img
          src={`https://ui-avatars.com/api/?name=${profile.username}&background=7c3aed&color=fff&size=150`}
          alt="Avatar"
          className="w-32 h-32 rounded-full border-4 border-gray-800 shadow-xl ring-2 ring-purple-500/20"
        />
      </div>

      <div className="flex-grow w-full">
        <div className="flex justify-between items-start">
          <div className="w-full mr-4">
            {isEditing ? (
              <div className="space-y-4 animate-in fade-in">
                <div>
                  <label className="text-xs text-purple-400 uppercase font-bold tracking-wider ml-1">
                    Name
                  </label>
                  <input
                    className="w-full bg-black/50 border border-gray-700 text-white rounded-lg px-3 py-2 mt-1 focus:outline-none focus:border-purple-500 focus:ring-1 focus:ring-purple-500/50"
                    value={editForm.name}
                    onChange={(e) =>
                      setEditForm({ ...editForm, name: e.target.value })
                    }
                  />
                </div>
                <div className="relative">
                  <label className="text-xs text-purple-400 uppercase font-bold tracking-wider ml-1">
                    Skill Level
                  </label>
                  <select
                    className="w-full bg-black/50 border border-gray-700 text-white rounded-lg px-3 py-2 mt-1 focus:outline-none focus:border-purple-500 focus:ring-1 focus:ring-purple-500/50 appearance-none cursor-pointer hover:bg-black/70 hover:border-gray-600 transition [&>option]:bg-gray-900 [&>option]:text-gray-300 [&>option]:py-2 [&>option:hover]:bg-purple-600 [&>option:checked]:bg-purple-700 [&>option:checked]:text-white"
                    value={editForm.skillLevelId}
                    onChange={(e) =>
                      setEditForm({
                        ...editForm,
                        skillLevelId: e.target.value,
                      })
                    }
                  >
                    {skillLevels.map((level) => (
                      <option
                        key={level.id}
                        value={level.id}
                        className="bg-gray-900 text-gray-300 hover:bg-purple-600"
                      >
                        {level.skillLevelName}
                      </option>
                    ))}
                  </select>
                  <div className="absolute right-3 top-9 pointer-events-none text-gray-500">
                    ▼
                  </div>
                </div>
              </div>
            ) : (
              <>
                <h1
                  className="text-4xl font-bold text-white mb-1"
                  style={{ fontFamily: "'Oswald', sans-serif" }}
                >
                  {profile.name}
                </h1>
                <p className="text-purple-400 text-sm font-medium mb-3">
                  @{profile.username}
                </p>

                <div className="inline-flex items-center px-3 py-1 rounded-full text-xs font-bold uppercase tracking-wide bg-purple-500/10 text-purple-300 border border-purple-500/20">
                  <Music size={14} className="mr-2" />
                  {profile.skillLevelName || "Novice"}
                </div>
              </>
            )}
          </div>

          <button
            onClick={() => (isEditing ? handleSave() : setIsEditing(true))}
            className={`px-6 py-2 rounded-lg text-sm font-bold uppercase tracking-wider transition shadow-lg ${
              isEditing
                ? "bg-green-600 hover:bg-green-500 text-white shadow-green-900/20"
                : "bg-gray-800 hover:bg-gray-700 text-gray-300 hover:text-white border border-gray-700"
            }`}
          >
            {isEditing ? "Save" : "Edit Profile"}
          </button>
        </div>

        <div className="mt-6 pt-6 border-t border-gray-800">
          <h3 className="text-gray-500 text-xs uppercase tracking-widest font-bold mb-2">
            Bio
          </h3>
          {isEditing ? (
            <textarea
              className="w-full bg-black/50 border border-gray-700 text-white rounded-lg px-3 py-2 focus:outline-none focus:border-purple-500 focus:ring-1 focus:ring-purple-500/50 h-24 resize-none"
              value={editForm.bio}
              onChange={(e) =>
                setEditForm({ ...editForm, bio: e.target.value })
              }
            />
          ) : (
            <p className="text-gray-300 leading-relaxed italic">
              {profile.bio || "No bio yet. Tell the world about your sound..."}
            </p>
          )}
        </div>
      </div>
    </div>
  );
}
