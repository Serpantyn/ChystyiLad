import React, { useEffect, useState } from "react";
import { useParams, useNavigate } from "react-router-dom";
import { useAuth } from "../context/AuthContext";
import { useUI } from "../context/UIContext";
import { tabApi } from "../api/tabApi";
import { BackgroundEffect } from "../components/shared/BackgroundEffect";
import { TabHeader } from "../components/tab/TabHeader";
import { TabViewerToolbar } from "../components/tab/TabViewerToolbar";
import { TabContent } from "../components/tab/TabContent";

export default function TabDetailsPage() {
  const { id } = useParams();
  const { user } = useAuth();
  const navigate = useNavigate();
  const { toast, confirm } = useUI();

  const [tab, setTab] = useState(null);
  const [loading, setLoading] = useState(true);
  const [copied, setCopied] = useState(false);

  const [parsedContent, setParsedContent] = useState("");
  const [tuning, setTuning] = useState("Standard");

  useEffect(() => {
    const fetchTab = async () => {
      try {
        const res = await tabApi.getById(id);
        const data = res.data;
        setTab(data);

        const tuningMatch = data.content.match(/^Tuning: (.*?)(\n\n|\n)/);
        if (tuningMatch) {
          setTuning(tuningMatch[1]);
          setParsedContent(data.content.replace(tuningMatch[0], ""));
        } else {
          setParsedContent(data.content);
        }
      } catch (error) {
        console.error("Failed to load tab", error);
        toast.error("Tab not found.");
        navigate("/");
      } finally {
        setLoading(false);
      }
    };

    fetchTab();
  }, [id, navigate]);

  const handleDelete = () => {
    confirm(
      "Delete Tab?",
      "Are you sure? This action cannot be undone.",
      async () => {
        try {
          await tabApi.delete(id);
          toast.success("Tab deleted successfully.");
          navigate("/profile");
        } catch (error) {
          toast.error("Failed to delete tab.");
        }
      }
    );
  };

  const handleCopy = () => {
    navigator.clipboard.writeText(tab.content);
    setCopied(true);
    toast.success("Copied to clipboard!");
    setTimeout(() => setCopied(false), 2000);
  };

  const handleEdit = () => {
    navigate(`/edit-tab/${tab.id}`);
  };

  if (loading)
    return <div className="text-white text-center mt-20">Loading tab...</div>;
  if (!tab) return null;

  const isAuthor = user && user.username === tab.authorUsername;

  return (
    <div className="min-h-screen bg-black text-white pb-20 relative overflow-hidden">
      <BackgroundEffect color="green" position="top-left" />

      <div className="container mx-auto px-4 py-8 max-w-5xl relative z-10">
        <TabHeader
          tab={tab}
          isAuthor={isAuthor}
          onEdit={handleEdit}
          onDelete={handleDelete}
        />

        <div className="bg-gray-900 rounded-xl border border-gray-800 overflow-hidden relative shadow-2xl ring-1 ring-white/5">
          <TabViewerToolbar
            tuning={tuning}
            copied={copied}
            onCopy={handleCopy}
          />
          <TabContent content={parsedContent} />
        </div>
      </div>
    </div>
  );
}
