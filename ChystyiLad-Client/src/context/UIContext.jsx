import React, { createContext, useContext, useState, useCallback } from "react";
import { X, CheckCircle, AlertCircle, Info, Trash2 } from "lucide-react";
import { motion, AnimatePresence } from "framer-motion";

const UIContext = createContext();

export const useUI = () => useContext(UIContext);

export const UIProvider = ({ children }) => {
  const [toasts, setToasts] = useState([]);
  const [confirmModal, setConfirmModal] = useState({
    isOpen: false,
    title: "",
    message: "",
    onConfirm: null,
    isLoading: false,
  });

  const addToast = useCallback((type, message) => {
    const id = Date.now();
    setToasts((prev) => [...prev, { id, type, message }]);
    setTimeout(() => removeToast(id), 4000);
  }, []);

  const removeToast = (id) => {
    setToasts((prev) => prev.filter((t) => t.id !== id));
  };

  const toast = {
    success: (msg) => addToast("success", msg),
    error: (msg) => addToast("error", msg),
    info: (msg) => addToast("info", msg),
  };

  const confirm = (title, message, onConfirmAction) => {
    setConfirmModal({
      isOpen: true,
      title,
      message,
      onConfirm: async () => {
        setConfirmModal((prev) => ({ ...prev, isLoading: true }));
        await onConfirmAction();
        setConfirmModal((prev) => ({
          ...prev,
          isOpen: false,
          isLoading: false,
        }));
      },
      isLoading: false,
    });
  };

  const closeConfirm = () => {
    setConfirmModal((prev) => ({ ...prev, isOpen: false }));
  };

  return (
    <UIContext.Provider value={{ toast, confirm }}>
      {children}
      <div className="fixed bottom-5 right-5 z-[100] flex flex-col gap-3 pointer-events-none">
        <AnimatePresence>
          {toasts.map((t) => (
            <Toast key={t.id} {...t} onClose={() => removeToast(t.id)} />
          ))}
        </AnimatePresence>
      </div>

      <AnimatePresence>
        {confirmModal.isOpen && (
          <ConfirmModal {...confirmModal} onCancel={closeConfirm} />
        )}
      </AnimatePresence>
    </UIContext.Provider>
  );
};

const Toast = ({ type, message, onClose }) => {
  const icons = {
    success: <CheckCircle size={20} className="text-green-400" />,
    error: <AlertCircle size={20} className="text-red-400" />,
    info: <Info size={20} className="text-blue-400" />,
  };

  const colors = {
    success: "border-green-500/20 bg-green-500/10",
    error: "border-red-500/20 bg-red-500/10",
    info: "border-blue-500/20 bg-blue-500/10",
  };

  return (
    <motion.div
      initial={{ opacity: 0, x: 50 }}
      animate={{ opacity: 1, x: 0 }}
      exit={{ opacity: 0, x: 50 }}
      className={`pointer-events-auto flex items-center gap-3 px-4 py-3 rounded-lg border backdrop-blur-md shadow-lg min-w-[300px] ${
        colors[type] || colors.info
      } border-l-4`}
    >
      {icons[type]}
      <p className="text-sm font-medium text-white flex-grow">{message}</p>
      <button onClick={onClose} className="text-white/50 hover:text-white">
        <X size={16} />
      </button>
    </motion.div>
  );
};

const ConfirmModal = ({ title, message, onConfirm, onCancel, isLoading }) => {
  return (
    <div className="fixed inset-0 z-[100] flex items-center justify-center p-4">
      <motion.div
        initial={{ opacity: 0 }}
        animate={{ opacity: 1 }}
        exit={{ opacity: 0 }}
        className="absolute inset-0 bg-black/80 backdrop-blur-sm"
        onClick={!isLoading ? onCancel : undefined}
      />
      <motion.div
        initial={{ scale: 0.9, opacity: 0 }}
        animate={{ scale: 1, opacity: 1 }}
        exit={{ scale: 0.9, opacity: 0 }}
        className="relative bg-gray-900 border border-gray-800 p-6 rounded-2xl shadow-2xl max-w-sm w-full ring-1 ring-purple-500/20"
      >
        <div className="flex items-center gap-3 mb-4 text-white">
          <div className="bg-red-500/10 p-2 rounded-full text-red-500">
            <Trash2 size={24} />
          </div>
          <h3
            className="text-xl font-bold uppercase tracking-wide"
            style={{ fontFamily: "'Oswald', sans-serif" }}
          >
            {title}
          </h3>
        </div>

        <p className="text-gray-400 mb-6 leading-relaxed">{message}</p>

        <div className="flex justify-end gap-3">
          <button
            onClick={onCancel}
            disabled={isLoading}
            className="px-4 py-2 text-sm font-bold uppercase tracking-wider text-gray-400 hover:text-white transition disabled:opacity-50"
          >
            Cancel
          </button>
          <button
            onClick={onConfirm}
            disabled={isLoading}
            className="px-6 py-2 bg-red-600 hover:bg-red-700 text-white rounded-lg text-sm font-bold uppercase tracking-wider shadow-lg shadow-red-900/20 transition flex items-center gap-2 disabled:opacity-50 disabled:cursor-not-allowed"
          >
            {isLoading ? "Processing..." : "Confirm"}
          </button>
        </div>
      </motion.div>
    </div>
  );
};
