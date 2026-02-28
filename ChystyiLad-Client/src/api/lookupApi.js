import api from "./axios";

export const lookupApi = {
  getSkillLevels: () => api.get("/lookup/skill-levels"),
  getInstruments: () => api.get("/lookup/instruments"),
  getDifficultyLevels: () => api.get("/lookup/difficulty-levels"),
};
