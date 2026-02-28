import React, { useState } from "react";
import { Link } from "react-router-dom";
import { Heart, MessageSquare, Music, Send, Trash2 } from "lucide-react";
import { postApi } from "../../api/postApi";
import { useAuth } from "../../context/AuthContext";

export default function PostCard({ post, onDelete }) {
  const { user } = useAuth();

  const [likes, setLikes] = useState(post.likeCount);
  const [isLiked, setIsLiked] = useState(post.isLikedByCurrentUser);
  const [commentCount, setCommentCount] = useState(post.commentCount);

  const [showComments, setShowComments] = useState(false);
  const [comments, setComments] = useState([]);
  const [commentsLoaded, setCommentsLoaded] = useState(false);
  const [newComment, setNewComment] = useState("");

  const handleLike = async () => {
    if (!user) return alert("Sign in to like!");

    const previousIsLiked = isLiked;
    const previousLikes = likes;

    setIsLiked(!isLiked);
    setLikes((prev) => (isLiked ? prev - 1 : prev + 1));

    try {
      await postApi.toggleLike(post.id);
    } catch (error) {
      console.error("Like error", error);
      setIsLiked(previousIsLiked);
      setLikes(previousLikes);
    }
  };

  const toggleComments = async () => {
    if (!showComments && !commentsLoaded) {
      try {
        const res = await postApi.getComments(post.id);
        setComments(res.data);
        setCommentCount(res.data.length);
        setCommentsLoaded(true);
      } catch (error) {
        console.error("Comments error", error);
      }
    }
    setShowComments(!showComments);
  };

  const handleSendComment = async (e) => {
    e.preventDefault();
    if (!newComment.trim()) return;
    try {
      const res = await postApi.addComment(post.id, newComment);

      setComments([...comments, res.data]);
      setCommentCount((prev) => prev + 1);
      setNewComment("");
    } catch (error) {
      console.error("Add comment error", error);
    }
  };

  return (
    <div className="bg-gray-900 border border-gray-800 rounded-xl p-6 mb-6 shadow-xl transition-all duration-300 hover:border-purple-500/30 hover:shadow-purple-500/10 group">
      <div className="flex justify-between items-start mb-4">
        <div>
          <h3
            className="text-xl font-bold text-white tracking-wide mb-1"
            style={{ fontFamily: "'Oswald', sans-serif" }}
          >
            {post.title}
          </h3>
          <p className="text-sm text-gray-500 flex items-center gap-2">
            By{" "}
            <span className="text-purple-400 font-medium hover:text-purple-300 transition cursor-pointer">
              @{post.authorUsername}
            </span>
            <span className="w-1 h-1 bg-gray-600 rounded-full"></span>
            {new Date(post.created).toLocaleDateString()}
          </p>
        </div>

        {user?.username === post.authorUsername && onDelete && (
          <button
            onClick={() => onDelete(post.id)}
            className="text-gray-600 hover:text-red-500 p-2 rounded-full hover:bg-red-500/10 transition"
            title="Delete post"
          >
            <Trash2 size={18} />
          </button>
        )}
      </div>

      <div className="text-gray-300 mb-5 whitespace-pre-wrap leading-relaxed">
        {post.content}
      </div>

      {post.linkedTabId && (
        <Link
          to={`/tab/${post.linkedTabId}`}
          className="block bg-black/40 border border-gray-800 rounded-lg p-4 mb-5 hover:border-purple-500/50 hover:bg-black/60 transition group/tab"
        >
          <div className="flex items-center gap-4">
            <div className="bg-gray-800 p-3 rounded-full text-purple-500 group-hover/tab:scale-110 transition-transform">
              <Music size={20} />
            </div>
            <div>
              <span className="block text-xs text-gray-500 uppercase tracking-wider mb-0.5">
                Attached Tab
              </span>
              <span className="font-bold text-white group-hover/tab:text-purple-400 transition">
                {post.linkedTabName || "View Tabulature"}
              </span>
            </div>
          </div>
        </Link>
      )}

      <div className="flex items-center gap-6 border-t border-gray-800 pt-4">
        <button
          onClick={handleLike}
          className={`flex items-center gap-2 transition font-medium group/like ${
            isLiked ? "text-red-500" : "text-gray-400 hover:text-red-500"
          }`}
        >
          <div
            className={`p-2 rounded-full transition ${
              isLiked ? "bg-red-500/10" : "group-hover/like:bg-red-500/10"
            }`}
          >
            <Heart
              size={20}
              fill={isLiked ? "currentColor" : "none"}
              className={isLiked ? "scale-110" : ""}
            />
          </div>
          <span className="text-sm">{likes}</span>
        </button>

        <button
          onClick={toggleComments}
          className={`flex items-center gap-2 transition font-medium group/comment ${
            showComments
              ? "text-purple-400"
              : "text-gray-400 hover:text-purple-400"
          }`}
        >
          <div
            className={`p-2 rounded-full transition ${
              showComments
                ? "bg-purple-500/10"
                : "group-hover/comment:bg-purple-500/10"
            }`}
          >
            <MessageSquare size={20} />
          </div>
          <span className="text-sm">{commentCount}</span>
        </button>
      </div>

      {showComments && (
        <div className="mt-4 pt-4 border-t border-gray-800 bg-black/20 -mx-6 -mb-6 px-6 pb-6 rounded-b-xl animate-in fade-in slide-in-from-top-2 duration-200">
          <div className="space-y-3 mb-4 max-h-60 overflow-y-auto pr-2 custom-scrollbar">
            {comments.length > 0 ? (
              comments.map((c) => (
                <div
                  key={c.id}
                  className="text-sm bg-gray-800/40 p-3 rounded-lg border border-gray-700/50"
                >
                  <div className="flex justify-between items-baseline mb-1">
                    <span className="font-bold text-purple-300">
                      {c.authorUsername}
                    </span>
                  </div>
                  <span className="text-gray-300">{c.content}</span>
                </div>
              ))
            ) : (
              <p className="text-gray-600 text-sm text-center py-2">
                No comments yet. Start the conversation!
              </p>
            )}
          </div>

          {user && (
            <form onSubmit={handleSendComment} className="flex gap-2">
              <input
                className="flex-grow bg-black text-white rounded-lg px-4 py-2 text-sm outline-none border border-gray-700 focus:border-purple-500 transition placeholder:text-gray-600"
                placeholder="Write a comment..."
                value={newComment}
                onChange={(e) => setNewComment(e.target.value)}
              />
              <button
                type="submit"
                disabled={!newComment.trim()}
                className="bg-purple-600 hover:bg-purple-700 text-white p-2 rounded-lg disabled:opacity-50 disabled:cursor-not-allowed transition shadow-lg shadow-purple-900/20"
              >
                <Send size={18} />
              </button>
            </form>
          )}
        </div>
      )}
    </div>
  );
}
