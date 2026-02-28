import React from "react";
import { Save } from "lucide-react";
import { FormInput } from "../shared/FormInput";
import { FormSelect } from "../shared/FormSelect";

export const SongDetailsPanel = ({
  formData,
  setFormData,
  instruments,
  difficulties,
  onSubmit,
  isEditMode,
}) => (
  <div className="bg-gray-900/80 backdrop-blur border border-gray-800 p-6 rounded-xl shadow-xl sticky top-24">
    <h2 className="text-lg font-bold mb-6 text-purple-400 uppercase tracking-wider border-b border-gray-800 pb-2">
      Song Details
    </h2>

    <div className="space-y-4">
      <FormInput
        label="Title"
        value={formData.title}
        onChange={(e) => setFormData({ ...formData, title: e.target.value })}
        placeholder="Enter Sandman"
      />

      <FormInput
        label="Artist / Desc"
        value={formData.description}
        onChange={(e) =>
          setFormData({ ...formData, description: e.target.value })
        }
        placeholder="Metallica"
      />

      <FormInput
        label="Tuning"
        value={formData.tuning}
        onChange={(e) => setFormData({ ...formData, tuning: e.target.value })}
      />

      <FormSelect
        label="Instrument"
        value={formData.instrumentId}
        onChange={(e) =>
          setFormData({ ...formData, instrumentId: e.target.value })
        }
        options={instruments}
        labelKey="instrumentName"
      />

      <FormSelect
        label="Difficulty"
        value={formData.difficultyLevelId}
        onChange={(e) =>
          setFormData({ ...formData, difficultyLevelId: e.target.value })
        }
        options={difficulties}
        labelKey="difficultyLevelName"
      />
    </div>

    <div className="mt-8 pt-6 border-t border-gray-800">
      <button
        onClick={onSubmit}
        className="w-full flex justify-center items-center gap-2 bg-purple-600 hover:bg-purple-700 font-bold uppercase tracking-wider py-3 rounded-lg shadow-lg shadow-purple-900/20 transition-transform active:scale-95"
      >
        <Save size={20} />
        <span>{isEditMode ? "Save Changes" : "Publish Tab"}</span>
      </button>
    </div>
  </div>
);
