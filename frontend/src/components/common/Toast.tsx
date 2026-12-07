"use client";

import React from "react";
import { Toaster, toast } from "sonner";
import { CheckCircle, AlertCircle, AlertTriangle, Info, X } from "lucide-react";

export { Toaster };

export const useToast = () => {
  return {
    success: (message: string, description?: string) => {
      toast.success(message, {
        description,
        icon: <CheckCircle className="h-5 w-5" />,
      });
    },
    error: (message: string, description?: string) => {
      toast.error(message, {
        description,
        icon: <AlertCircle className="h-5 w-5" />,
      });
    },
    warning: (message: string, description?: string) => {
      toast.warning(message, {
        description,
        icon: <AlertTriangle className="h-5 w-5" />,
      });
    },
    info: (message: string, description?: string) => {
      toast.info(message, {
        description,
        icon: <Info className="h-5 w-5" />,
      });
    },
    loading: (message: string) => {
      return toast.loading(message);
    },
    dismiss: (toastId?: string | number) => {
      toast.dismiss(toastId);
    },
  };
};

interface AlertProps {
  type: "success" | "error" | "warning" | "info";
  title?: string;
  message: string;
  onClose?: () => void;
  closeable?: boolean;
}

export const Alert: React.FC<AlertProps> = ({
  type,
  title,
  message,
  onClose,
  closeable = true,
}) => {
  const styles = {
    success: "bg-green-50 border-green-200 text-green-800",
    error: "bg-red-50 border-red-200 text-red-800",
    warning: "bg-yellow-50 border-yellow-200 text-yellow-800",
    info: "bg-blue-50 border-blue-200 text-blue-800",
  };

  const icons = {
    success: <CheckCircle className="h-5 w-5" />,
    error: <AlertCircle className="h-5 w-5" />,
    warning: <AlertTriangle className="h-5 w-5" />,
    info: <Info className="h-5 w-5" />,
  };

  return (
    <div className={`border rounded-lg p-4 flex gap-3 ${styles[type]}`}>
      <div className="flex-shrink-0">{icons[type]}</div>
      <div className="flex-1">
        {title && <h3 className="font-medium mb-1">{title}</h3>}
        <p className="text-sm">{message}</p>
      </div>
      {closeable && (
        <button
          onClick={onClose}
          className="flex-shrink-0 hover:opacity-70 transition-opacity"
        >
          <X className="h-5 w-5" />
        </button>
      )}
    </div>
  );
};

Alert.displayName = "Alert";
