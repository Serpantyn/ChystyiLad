import React, { useEffect, useState } from "react";
import { postApi } from "../../api/postApi";
import PostCard from "../shared/PostCard";
import CreatePostForm from "./CreatePostForm";
import { useAuth } from "../../context/AuthContext";
import { Activity } from "lucide-react";

export default function Feed() {
  const { user } = useAuth();
  const [posts, setPosts] = useState([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    loadPosts();
  }, []);

  const loadPosts = async () => {
    try {
      const res = await postApi.getAll();
      setPosts(
        res.data.sort((a, b) => new Date(b.created) - new Date(a.created))
      );
    } catch (e) {
      console.error(e);
    } finally {
      setLoading(false);
    }
  };

  const handleDeletePost = async (id) => {
    if (!window.confirm("Delete this post?")) return;
    try {
      await postApi.delete(id);
      setPosts(posts.filter((p) => p.id !== id));
    } catch (e) {
      alert("Error deleting post");
    }
  };

  return (
    <div className="container mx-auto px-4 py-12 max-w-3xl relative z-10">
      <CreatePostForm onPostCreated={loadPosts} />

      <div className="flex items-center gap-3 mb-8 border-b border-gray-800 pb-4">
        <div className="bg-purple-900/30 p-2 rounded-lg text-purple-400">
          <Activity size={24} />
        </div>
        <h2
          className="text-2xl font-bold text-white tracking-wide"
          style={{ fontFamily: "'Oswald', sans-serif" }}
        >
          Community Feed
        </h2>
      </div>

      <div className="space-y-6">
        {loading ? (
          <div className="text-center py-20">
            <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-purple-500 mx-auto mb-4"></div>
            <p className="text-gray-500">Loading feed...</p>
          </div>
        ) : posts.length > 0 ? (
          posts.map((post) => (
            <PostCard key={post.id} post={post} onDelete={handleDeletePost} />
          ))
        ) : (
          <div className="text-center py-20 bg-gray-900/50 rounded-xl border border-dashed border-gray-800">
            <p className="text-gray-400 text-lg mb-2">It's quiet here...</p>
            <p className="text-gray-600 text-sm">
              Be the first to share your sound!
            </p>
          </div>
        )}
      </div>
    </div>
  );
}
