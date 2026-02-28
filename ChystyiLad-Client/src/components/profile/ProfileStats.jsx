import React from "react";
import { Music, Heart, FileText } from "lucide-react";

export default function ProfileStats({ tabsCount, postsCount, totalLikes }) {
  return (
    <div className="grid grid-cols-2 md:grid-cols-3 gap-4 mb-12">
      <StatCard icon={<Music />} label="Tabs Created" value={tabsCount} />
      <StatCard icon={<FileText />} label="Posts Shared" value={postsCount} />
      <StatCard icon={<Heart />} label="Likes Received" value={totalLikes} />
    </div>
  );
}

function StatCard({ icon, label, value }) {
  return (
    <div className="bg-gray-900 border border-gray-800 p-5 rounded-xl flex items-center gap-4 transition hover:border-purple-500/30 group">
      <div className="p-3 bg-gray-800 text-purple-500 rounded-full group-hover:scale-110 transition-transform shadow-lg shadow-black/50">
        {icon}
      </div>
      <div>
        <p className="text-2xl font-bold text-white leading-none">{value}</p>
        <p className="text-[10px] text-gray-500 uppercase tracking-widest font-bold mt-1">
          {label}
        </p>
      </div>
    </div>
  );
}
