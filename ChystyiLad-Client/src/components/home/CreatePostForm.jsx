import React, { useState, useEffect } from "react";
import { useAuth } from "../../context/AuthContext";
import { postApi } from "../../api/postApi";
import { tabApi } from "../../api/tabApi";
import { PenTool } from "lucide-react";

export default function CreatePostForm({ onPostCreated }) {
  const { user } = useAuth();
  const [isCreating, setIsCreating] = useState(false);
  const [myTabs, setMyTabs] = useState([]);
  const [newPost, setNewPost] = useState({ title: "", content: "", tabId: "" });

  useEffect(() => {
    if (user && isCreating) {
      loadMyTabs();
    }
  }, [user, isCreating]);

  const loadMyTabs = async () => {
    try {
      const res = await tabApi.getAll(user.id);
      setMyTabs(res.data);
    } catch (e) {
      console.error(e);
    }
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    if (!newPost.title || !newPost.content)
      return alert("All fields are required!");

    try {
      const payload = {
        Title: newPost.title,
        Content: newPost.content,
        UserId: user.id,
        TabId: newPost.tabId ? Number(newPost.tabId) : null,
      };

      await postApi.create(payload);
      setNewPost({ title: "", content: "", tabId: "" });
      setIsCreating(false);
      if (onPostCreated) onPostCreated();
    } catch (error) {
      alert("Error creating post");
    }
  };

  if (!user) return null;

  return (
    <div className="mb-10">
      {!isCreating ? (
        <button
          onClick={() => setIsCreating(true)}
          className="group w-full bg-gray-900/50 backdrop-blur-sm border border-gray-800 p-6 rounded-xl text-left flex items-center gap-4 hover:border-purple-500/50 hover:bg-gray-900 transition-all duration-300 shadow-lg hover:shadow-purple-500/10"
        >
          <div className="bg-gray-800 p-3 rounded-full text-purple-400 group-hover:scale-110 transition-transform">
            <PenTool size={20} />
          </div>
          <div>
            <p className="text-gray-300 font-medium group-hover:text-white transition-colors">
              Share something, {user.username}...
            </p>
            <p className="text-xs text-gray-500 mt-1">
              Create a post or share a tab
            </p>
          </div>
        </button>
      ) : (
        <form
          onSubmit={handleSubmit}
          className="bg-gray-900 border border-gray-800 p-6 rounded-xl shadow-2xl animate-in fade-in slide-in-from-top-4 duration-300 ring-1 ring-purple-500/20"
        >
          <h3 className="text-xl font-bold mb-6 text-white flex items-center gap-2">
            <span className="text-purple-500">Create</span> Post
          </h3>

          <div className="space-y-4">
            <input
              className="w-full bg-black/50 rounded-lg p-3 text-white border border-gray-700 outline-none focus:border-purple-500 focus:ring-1 focus:ring-purple-500/50 transition-all placeholder:text-gray-600"
              placeholder="Post Title"
              value={newPost.title}
              onChange={(e) =>
                setNewPost({ ...newPost, title: e.target.value })
              }
            />

            <textarea
              className="w-full bg-black/50 rounded-lg p-3 text-white border border-gray-700 outline-none h-32 resize-none focus:border-purple-500 focus:ring-1 focus:ring-purple-500/50 transition-all placeholder:text-gray-600"
              placeholder="What's on your mind?..."
              value={newPost.content}
              onChange={(e) =>
                setNewPost({ ...newPost, content: e.target.value })
              }
            />

            <div className="relative">
              <select
                className="w-full bg-black/50 rounded-lg p-3 text-gray-300 border border-gray-700 outline-none focus:border-purple-500 focus:ring-1 focus:ring-purple-500/50 appearance-none cursor-pointer hover:bg-black/70 hover:border-gray-600 transition [&>option]:bg-gray-900 [&>option]:text-gray-300 [&>option]:py-2 [&>option:hover]:bg-purple-600 [&>option:checked]:bg-purple-700 [&>option:checked]:text-white"
                value={newPost.tabId}
                onChange={(e) =>
                  setNewPost({ ...newPost, tabId: e.target.value })
                }
              >
                <option value="" className="bg-gray-900 text-gray-400">
                  Attach a Tab (Optional)
                </option>
                {myTabs.map((tab) => (
                  <option
                    key={tab.id}
                    value={tab.id}
                    className="bg-gray-900 text-gray-300 hover:bg-purple-600"
                  >
                    {tab.title}
                  </option>
                ))}
              </select>
              <div className="absolute right-3 top-3.5 pointer-events-none text-gray-500">
                ▼
              </div>
            </div>
          </div>

          <div className="flex gap-3 justify-end mt-6 pt-4 border-t border-gray-800">
            <button
              type="button"
              onClick={() => setIsCreating(false)}
              className="px-4 py-2 text-gray-400 hover:text-white hover:bg-white/5 rounded-lg transition"
            >
              Cancel
            </button>
            <button
              type="submit"
              className="px-6 py-2 bg-purple-600 hover:bg-purple-700 text-white font-bold rounded-lg shadow-lg shadow-purple-900/20 hover:shadow-purple-900/40 transition-all transform hover:-translate-y-0.5"
            >
              Publish
            </button>
          </div>
        </form>
      )}
    </div>
  );
}
