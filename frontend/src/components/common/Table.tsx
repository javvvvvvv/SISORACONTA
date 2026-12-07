"use client";

import React, { ReactNode } from "react";
import { cn } from "@/lib/utils";
import { ChevronLeft, ChevronRight } from "lucide-react";

export interface TableColumn<T> {
  key: keyof T;
  header: string;
  render?: (value: any, row: T) => ReactNode;
  sortable?: boolean;
  width?: string;
  align?: "left" | "center" | "right";
}

interface TableProps<T> {
  columns: TableColumn<T>[];
  data: T[];
  onRowClick?: (row: T) => void;
  isLoading?: boolean;
  emptyMessage?: string;
  pagination?: {
    page: number;
    pageSize: number;
    total: number;
    onPageChange: (page: number) => void;
  };
  selectedRows?: (T & { id: string })[];
  onRowSelectionChange?: (rows: (T & { id: string })[]) => void;
}

export const Table = React.forwardRef<HTMLTableElement, TableProps<any>>(
  (
    {
      columns,
      data,
      onRowClick,
      isLoading = false,
      emptyMessage = "No hay datos",
      pagination,
      selectedRows = [],
      onRowSelectionChange,
    },
    ref
  ) => {
    const totalPages = pagination ? Math.ceil(pagination.total / pagination.pageSize) : 1;

    return (
      <div className="overflow-x-auto border border-gray-200 rounded-lg">
        <table ref={ref} className="w-full">
          <thead className="bg-gray-50 border-b border-gray-200">
            <tr>
              {onRowSelectionChange && (
                <th className="px-4 py-3 w-10">
                  <input
                    type="checkbox"
                    onChange={(e) => {
                      if (e.target.checked) {
                        onRowSelectionChange(
                          data.map((row) => ({ ...row, id: (row as any).id }))
                        );
                      } else {
                        onRowSelectionChange([]);
                      }
                    }}
                    checked={selectedRows.length === data.length && data.length > 0}
                  />
                </th>
              )}
              {columns.map((column) => (
                <th
                  key={String(column.key)}
                  className={cn(
                    "px-4 py-3 text-left text-sm font-semibold text-gray-700",
                    column.width && `w-[${column.width}]`,
                    column.align === "center" && "text-center",
                    column.align === "right" && "text-right"
                  )}
                >
                  <div className="flex items-center gap-2">
                    {column.header}
                    {column.sortable && <span className="text-gray-400">⇅</span>}
                  </div>
                </th>
              ))}
            </tr>
          </thead>
          <tbody>
            {isLoading && (
              <tr>
                <td colSpan={columns.length + (onRowSelectionChange ? 1 : 0)} className="px-4 py-8 text-center text-gray-500">
                  Cargando...
                </td>
              </tr>
            )}
            {!isLoading && data.length === 0 && (
              <tr>
                <td colSpan={columns.length + (onRowSelectionChange ? 1 : 0)} className="px-4 py-8 text-center text-gray-500">
                  {emptyMessage}
                </td>
              </tr>
            )}
            {!isLoading &&
              data.map((row, rowIndex) => (
                <tr
                  key={rowIndex}
                  onClick={() => onRowClick?.(row)}
                  className={cn(
                    "border-b border-gray-200 hover:bg-gray-50 transition-colors",
                    onRowClick && "cursor-pointer"
                  )}
                >
                  {onRowSelectionChange && (
                    <td className="px-4 py-3 w-10">
                      <input
                        type="checkbox"
                        checked={selectedRows.some((sr) => sr.id === (row as any).id)}
                        onChange={() => {
                          if (selectedRows.some((sr) => sr.id === (row as any).id)) {
                            onRowSelectionChange(
                              selectedRows.filter((sr) => sr.id !== (row as any).id)
                            );
                          } else {
                            onRowSelectionChange([...selectedRows, { ...row, id: (row as any).id }]);
                          }
                        }}
                      />
                    </td>
                  )}
                  {columns.map((column) => {
                    const value = row[column.key];
                    const cellContent = column.render
                      ? column.render(value, row)
                      : String(value);

                    return (
                      <td
                        key={String(column.key)}
                        className={cn(
                          "px-4 py-3 text-sm text-gray-900",
                          column.align === "center" && "text-center",
                          column.align === "right" && "text-right"
                        )}
                      >
                        {cellContent}
                      </td>
                    );
                  })}
                </tr>
              ))}
          </tbody>
        </table>

        {/* Pagination */}
        {pagination && (
          <div className="px-4 py-3 bg-gray-50 border-t border-gray-200 flex items-center justify-between">
            <div className="text-sm text-gray-600">
              Mostrando {(pagination.page - 1) * pagination.pageSize + 1} a{" "}
              {Math.min(pagination.page * pagination.pageSize, pagination.total)} de{" "}
              {pagination.total}
            </div>
            <div className="flex gap-2">
              <button
                onClick={() => pagination.onPageChange(pagination.page - 1)}
                disabled={pagination.page === 1}
                className="p-2 hover:bg-gray-200 disabled:opacity-50 disabled:cursor-not-allowed rounded"
              >
                <ChevronLeft className="h-4 w-4" />
              </button>
              <div className="flex items-center gap-1">
                {Array.from({ length: Math.min(5, totalPages) }).map((_, i) => {
                  const pageNum = i + 1;
                  return (
                    <button
                      key={pageNum}
                      onClick={() => pagination.onPageChange(pageNum)}
                      className={cn(
                        "px-2 py-1 rounded text-sm",
                        pagination.page === pageNum
                          ? "bg-blue-600 text-white"
                          : "hover:bg-gray-200"
                      )}
                    >
                      {pageNum}
                    </button>
                  );
                })}
              </div>
              <button
                onClick={() => pagination.onPageChange(pagination.page + 1)}
                disabled={pagination.page === totalPages}
                className="p-2 hover:bg-gray-200 disabled:opacity-50 disabled:cursor-not-allowed rounded"
              >
                <ChevronRight className="h-4 w-4" />
              </button>
            </div>
          </div>
        )}
      </div>
    );
  }
);

Table.displayName = "Table";
