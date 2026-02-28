import React from "react";
import PostCard from "../shared/PostCard";

export default function PostsList({ posts, onDelete }) {
  return (
    <div>
      <h2
        className="text-2xl font-bold text-white mb-6 pb-2 border-b border-gray-800 flex items-center gap-2"
        style={{ fontFamily: "'Oswald', sans-serif" }}
      >
        <span className="text-purple-500">My</span> Posts
      </h2>

      {posts.length > 0 ? (
        <div className="space-y-6">
          {posts.map((post) => (
            <PostCard key={post.id} post={post} onDelete={onDelete} />
          ))}
        </div>
      ) : (
        <div className="text-center py-12 bg-gray-900/30 rounded-xl border border-dashed border-gray-800">
          <p className="text-gray-500 text-sm">
            You haven't shared any posts yet.
          </p>
        </div>
      )}
    </div>
  );
}
