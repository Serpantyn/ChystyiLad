import api from "./axios";

export const postApi = {
  getAll: () => api.get("/posts"),
  create: (data) => api.post("/posts", data),
  delete: (id) => api.delete(`/posts/${id}`),

  toggleLike: (postId) => api.post("/likes/toggle", { postId }),

  getComments: (postId) => api.get(`/posts/${postId}/comments`),
  addComment: (postId, content) => api.post("/comments", { postId, content }),
  deleteComment: (commentId) => api.delete(`/comments/${commentId}`),
};
