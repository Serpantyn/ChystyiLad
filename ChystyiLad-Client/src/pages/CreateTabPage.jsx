import React, { useState, useEffect } from "react";
import { useNavigate, useParams } from "react-router-dom";
import { useAuth } from "../context/AuthContext";
import { useUI } from "../context/UIContext";
import { tabApi } from "../api/tabApi";
import { lookupApi } from "../api/lookupApi";
import { BackgroundEffect } from "../components/shared/BackgroundEffect";
import { PageHeader } from "../components/tab/PageHeader";
import { SongDetailsPanel } from "../components/tab/SongDetailsPanel";
import { EditorToolbar } from "../components/tab/EditorToolbar";
import { TabEditor } from "../components/tab/TabEditor";

const EMPTY_MEASURE = `
e|-----------------------|-----------------------|
B|-----------------------|-----------------------|
G|-----------------------|-----------------------|
D|-----------------------|-----------------------|
A|-----------------------|-----------------------|
E|-----------------------|-----------------------|
`;

export default function CreateTabPage() {
  const navigate = useNavigate();
  const { id } = useParams();
  const { user } = useAuth();
  const { toast, confirm } = useUI();
  const isEditMode = Boolean(id);

  const [loading, setLoading] = useState(true);
  const [instruments, setInstruments] = useState([]);
  const [difficulties, setDifficulties] = useState([]);

  const [formData, setFormData] = useState({
    title: "",
    description: "",
    tuning: "Standard E",
    instrumentId: 1,
    difficultyLevelId: 1,
    content: EMPTY_MEASURE,
  });

  useEffect(() => {
    const initPage = async () => {
      try {
        setLoading(true);

        const [instRes, diffRes] = await Promise.all([
          lookupApi.getInstruments(),
          lookupApi.getDifficultyLevels(),
        ]);

        setInstruments(instRes.data);
        setDifficulties(diffRes.data);

        if (!isEditMode) {
          if (instRes.data.length > 0)
            setFormData((prev) => ({
              ...prev,
              instrumentId: instRes.data[0].id,
            }));
          if (diffRes.data.length > 0)
            setFormData((prev) => ({
              ...prev,
              difficultyLevelId: diffRes.data[0].id,
            }));
        }

        if (isEditMode) {
          const tabRes = await tabApi.getById(id);
          const tabData = tabRes.data;

          let parsedTuning = "Standard E";
          let parsedContent = tabData.content;

          const tuningMatch = tabData.content.match(/^Tuning: (.*?)(\n\n|\n)/);
          if (tuningMatch) {
            parsedTuning = tuningMatch[1];
            parsedContent = tabData.content.replace(tuningMatch[0], "");
          }

          setFormData({
            title: tabData.title,
            description: tabData.description || "",
            tuning: parsedTuning,
            instrumentId:
              findIdByName(instRes.data, tabData.instrumentName) ||
              instRes.data[0]?.id,
            difficultyLevelId:
              findIdByName(diffRes.data, tabData.difficultyLevelName) ||
              diffRes.data[0]?.id,
            content: parsedContent,
          });
        }
      } catch (error) {
        console.error("Error loading page data", error);
        toast.error("Failed to load editor data.");
        navigate("/profile");
      } finally {
        setLoading(false);
      }
    };

    initPage();
  }, [id, isEditMode, navigate]);

  const findIdByName = (list, name) => {
    const item = list.find(
      (x) => x.instrumentName === name || x.difficultyLevelName === name
    );
    return item ? item.id : null;
  };

  const addMeasure = () => {
    setFormData((prev) => ({
      ...prev,
      content: prev.content + "\n" + EMPTY_MEASURE,
    }));
  };

  const clearEditor = () => {
    confirm("Clear Editor?", "All current changes will be lost.", async () => {
      setFormData((prev) => ({ ...prev, content: EMPTY_MEASURE }));
      toast.info("Editor cleared.");
    });
  };

  const handleSubmit = async (e) => {
    if (!formData.title || !formData.content) {
      toast.error("Title and content are required!");
      return;
    }

    try {
      const finalContent = `Tuning: ${formData.tuning}\n\n${formData.content}`;

      const payload = {
        Title: formData.title,
        Description: formData.description,
        Content: finalContent,
        IsPublic: true,
        UserId: user.id,
        InstrumentId: Number(formData.instrumentId),
        DifficultyLevelId: Number(formData.difficultyLevelId),
      };

      if (isEditMode) {
        await tabApi.update(id, payload);
        toast.success("Tab updated successfully!");
      } else {
        await tabApi.create(payload);
        toast.success("New tab published!");
      }
      navigate("/profile");
    } catch (error) {
      console.error(error);
      toast.error("Failed to save tab.");
    }
  };

  if (loading)
    return (
      <div className="text-white text-center mt-20">Loading editor...</div>
    );

  return (
    <div className="min-h-screen bg-black text-white pb-20 relative overflow-hidden">
      <BackgroundEffect color="purple" position="top-right" />
      <div className="container mx-auto px-6 py-8 max-w-[1600px] relative z-10">
        <PageHeader isEditMode={isEditMode} />
        <div className="grid grid-cols-1 lg:grid-cols-5 gap-8">
          <div className="lg:col-span-1 space-y-6">
            <SongDetailsPanel
              formData={formData}
              setFormData={setFormData}
              instruments={instruments}
              difficulties={difficulties}
              onSubmit={handleSubmit}
              isEditMode={isEditMode}
            />
          </div>
          <div className="lg:col-span-4 h-full flex flex-col">
            <div className="bg-gray-900 border border-gray-800 rounded-xl shadow-2xl flex flex-col flex-grow overflow-hidden h-[85vh]">
              <EditorToolbar onAddMeasure={addMeasure} onClear={clearEditor} />
              <TabEditor
                content={formData.content}
                onChange={(e) =>
                  setFormData({ ...formData, content: e.target.value })
                }
              />
            </div>
          </div>
        </div>
      </div>
    </div>
  );
}
