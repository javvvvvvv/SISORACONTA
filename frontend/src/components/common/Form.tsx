"use client";

import React, { ReactNode, FormHTMLAttributes } from "react";
import { cn } from "@/lib/utils";
import { FieldValues, UseFormReturn } from "react-hook-form";

interface FormProps<T extends FieldValues>
  extends Omit<FormHTMLAttributes<HTMLFormElement>, "onSubmit"> {
  form: UseFormReturn<T>;
  children: ReactNode;
  onSubmit: (data: T) => Promise<void> | void;
  isSubmitting?: boolean;
}

export const Form = React.forwardRef<
  HTMLFormElement,
  FormProps<any>
>(
  (
    {
      form,
      children,
      onSubmit,
      isSubmitting = false,
      className,
      ...props
    },
    ref
  ) => {
    return (
      <form
        ref={ref}
        onSubmit={form.handleSubmit(onSubmit)}
        className={cn("space-y-6", className)}
        {...props}
      >
        {children}
      </form>
    );
  }
);

Form.displayName = "Form";

interface FormFieldProps {
  label?: string;
  error?: string;
  hint?: string;
  required?: boolean;
  children: ReactNode;
}

export const FormField: React.FC<FormFieldProps> = ({
  label,
  error,
  hint,
  required = false,
  children,
}) => {
  return (
    <div className="space-y-2">
      {label && (
        <label className="block text-sm font-medium text-gray-700">
          {label}
          {required && <span className="text-red-600 ml-1">*</span>}
        </label>
      )}
      {children}
      {error && <p className="text-sm text-red-600">{error}</p>}
      {hint && !error && <p className="text-sm text-gray-500">{hint}</p>}
    </div>
  );
};

FormField.displayName = "FormField";

interface FormRowProps {
  children: ReactNode;
  cols?: 1 | 2 | 3 | 4;
}

export const FormRow: React.FC<FormRowProps> = ({ children, cols = 2 }) => {
  const colsClass = {
    1: "grid-cols-1",
    2: "grid-cols-1 md:grid-cols-2",
    3: "grid-cols-1 md:grid-cols-3",
    4: "grid-cols-1 md:grid-cols-4",
  };

  return (
    <div className={cn("grid gap-4", colsClass[cols])}>
      {children}
    </div>
  );
};

FormRow.displayName = "FormRow";

interface FormSectionProps {
  title?: string;
  description?: string;
  children: ReactNode;
}

export const FormSection: React.FC<FormSectionProps> = ({
  title,
  description,
  children,
}) => {
  return (
    <div className="space-y-4">
      {(title || description) && (
        <div>
          {title && <h3 className="text-lg font-semibold text-gray-900">{title}</h3>}
          {description && <p className="text-sm text-gray-600 mt-1">{description}</p>}
        </div>
      )}
      <div className="space-y-4">{children}</div>
    </div>
  );
};

FormSection.displayName = "FormSection";

interface FormActionsProps {
  children: ReactNode;
  align?: "left" | "center" | "right";
}

export const FormActions: React.FC<FormActionsProps> = ({
  children,
  align = "right",
}) => {
  const alignClass = {
    left: "justify-start",
    center: "justify-center",
    right: "justify-end",
  };

  return (
    <div className={cn("flex gap-2 pt-6 border-t border-gray-200", alignClass[align])}>
      {children}
    </div>
  );
};

FormActions.displayName = "FormActions";
