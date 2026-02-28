import api from "./axios";

export const tabApi = {
  getAll: (userId) => api.get("/tabs", { params: { userId } }),
  getById: (id) => api.get(`/tabs/${id}`),
  create: (data) => api.post("/tabs", data),
  delete: (id) => api.delete(`/tabs/${id}`),
  update: (id, data) => api.put(`/tabs/${id}`, data),
};
