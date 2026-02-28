import React, { useEffect, useState } from "react";
import { useAuth } from "../context/AuthContext";
import { useUI } from "../context/UIContext";
import { userApi } from "../api/userApi";
import { lookupApi } from "../api/lookupApi";
import { tabApi } from "../api/tabApi";
import { postApi } from "../api/postApi";
import ProfileHeader from "../components/profile/ProfileHeader";
import ProfileStats from "../components/profile/ProfileStats";
import TabsList from "../components/profile/TabsList";
import PostsList from "../components/profile/PostsList";

export default function ProfilePage() {
  const { user: authUser } = useAuth();
  const { toast, confirm } = useUI();
  const [profile, setProfile] = useState(null);
  const [loading, setLoading] = useState(true);

  const [skillLevels, setSkillLevels] = useState([]);
  const [tabs, setTabs] = useState([]);
  const [myPosts, setMyPosts] = useState([]);

  useEffect(() => {
    if (!authUser?.id) {
      setLoading(false);
      return;
    }

    const fetchData = async () => {
      try {
        setLoading(true);

        const [profileRes, skillsRes, tabsRes, allPostsRes] = await Promise.all(
          [
            userApi.getById(authUser.id),
            lookupApi.getSkillLevels(),
            tabApi.getAll(authUser.id),
            postApi.getAll(),
          ]
        );

        const userData = profileRes.data;
        setProfile(userData);
        setSkillLevels(skillsRes.data);
        setTabs(tabsRes.data);

        const userPosts = allPostsRes.data.filter(
          (p) => p.authorUsername === userData.username
        );

        setMyPosts(
          userPosts.sort((a, b) => new Date(b.created) - new Date(a.created))
        );
      } catch (error) {
        console.error("Failed to load data", error);
        toast.error("Failed to load profile data.");
      } finally {
        setLoading(false);
      }
    };

    fetchData();
  }, [authUser]);

  const handleProfileSave = async (editForm) => {
    try {
      await userApi.update(authUser.id, {
        name: editForm.name,
        bio: editForm.bio,
        skillLevelId: Number(editForm.skillLevelId),
      });

      const selectedSkillName = skillLevels.find(
        (s) => s.id === Number(editForm.skillLevelId)
      )?.skillLevelName;

      toast.success("Profile updated successfully!");

      setProfile({
        ...profile,
        name: editForm.name,
        bio: editForm.bio,
        skillLevelName: selectedSkillName,
      });
    } catch (error) {
      toast.error("Failed to save changes.");
    }
  };

  const handleDeleteTab = (tabId) => {
    confirm(
      "Delete Tab?",
      "Are you sure you want to delete this tab? This action cannot be undone.",
      async () => {
        try {
          await tabApi.delete(tabId);

          setTabs(tabs.filter((t) => t.id !== tabId));

          const updatedPosts = myPosts.filter((p) => p.linkedTabId !== tabId);
          setMyPosts(updatedPosts);

          setProfile((prev) => ({
            ...prev,
            tabsCount: prev.tabsCount - 1,
            postsCount: updatedPosts.length,
          }));

          toast.success("Tab deleted.");
        } catch (error) {
          toast.error("Failed to delete tab.");
        }
      }
    );
  };

  const handleDeletePost = (postId) => {
    confirm(
      "Delete Post?",
      "Are you sure you want to remove this post?",
      async () => {
        try {
          await postApi.delete(postId);

          setMyPosts(myPosts.filter((p) => p.id !== postId));

          setProfile((prev) => ({ ...prev, postsCount: prev.postsCount - 1 }));

          toast.success("Post removed.");
        } catch (error) {
          toast.error("Failed to delete post.");
        }
      }
    );
  };

  const totalLikesReceived = myPosts.reduce(
    (sum, post) => sum + post.likeCount,
    0
  );

  if (loading)
    return (
      <div className="text-white text-center mt-20">Loading profile...</div>
    );

  if (!profile)
    return (
      <div className="text-red-500 text-center mt-20">
        Error loading profile data.
      </div>
    );

  return (
    <div className="min-h-screen bg-black text-white relative overflow-hidden pb-20">
      <div className="absolute top-[-10%] left-[20%] w-[600px] h-[600px] bg-purple-900/10 rounded-full blur-[120px] pointer-events-none" />
      <div className="container mx-auto px-4 py-10 max-w-4xl relative z-10">
        <ProfileHeader
          profile={profile}
          skillLevels={skillLevels}
          onSave={handleProfileSave}
        />
        <ProfileStats
          tabsCount={profile.tabsCount}
          postsCount={profile.postsCount}
          totalLikes={totalLikesReceived}
        />
        <TabsList tabs={tabs} onDelete={handleDeleteTab} />
        <PostsList posts={myPosts} onDelete={handleDeletePost} />
      </div>
    </div>
  );
}
