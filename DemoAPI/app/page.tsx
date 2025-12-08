"use client"

import { useState, useEffect, useMemo } from "react"
import { Button } from "@/components/ui/button"
import { Input } from "@/components/ui/input"
import { Dialog, DialogContent, DialogDescription, DialogHeader, DialogTitle } from "@/components/ui/dialog"
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from "@/components/ui/table"
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from "@/components/ui/select"
import { Spinner } from "@/components/ui/spinner"
import {
    AlertDialog,
    AlertDialogAction,
    AlertDialogCancel,
    AlertDialogContent,
    AlertDialogDescription,
    AlertDialogHeader,
    AlertDialogTitle,
} from "@/components/ui/alert-dialog"
import { Badge } from "@/components/ui/badge"
import { Search, Plus, Edit2, Trash2, ChevronLeft, ChevronRight } from "lucide-react"

// --- CẤU HÌNH ĐỊA CHỈ BACKEND ---
// Nếu có biến môi trường (Docker) thì dùng, không thì dùng Localhost HTTPS (Visual Studio)
const API_ROOT = process.env.NEXT_PUBLIC_API_URL || "http://localhost:54345";
const API_BASE_URL = `${API_ROOT}/api`;

interface Student {
    id: number
    fullName: string
    dateOfBirth: string
    major: string
    gpa: number
}

interface FormData {
    id?: number
    fullName: string
    dateOfBirth: string
    major: string
    gpa: number
}

const MAJORS = [
    "CNTT - Công nghệ thông tin",
    "Kinh tế - Kinh tế học",
    "Ngôn ngữ Anh - Tiếng Anh",
    "Quản trị kinh doanh",
    "Kỹ thuật điện",
    "Kỹ thuật cơ khí",
    "Xây dựng",
    "Điện tử - Viễn thông",
]

export default function Home() {
    const [students, setStudents] = useState<Student[]>([])
    const [loading, setLoading] = useState(true)
    const [error, setError] = useState<string | null>(null)
    const [isDialogOpen, setIsDialogOpen] = useState(false)
    const [isDeleteDialogOpen, setIsDeleteDialogOpen] = useState(false)
    const [selectedStudentId, setSelectedStudentId] = useState<number | null>(null)
    const [searchTerm, setSearchTerm] = useState("")
    const [currentPage, setCurrentPage] = useState(1)

    const [formData, setFormData] = useState<FormData>({
        fullName: "",
        dateOfBirth: "",
        major: "",
        gpa: 0,
    })
    const [isEditMode, setIsEditMode] = useState(false)

    const itemsPerPage = 10

    // --- 1. HÀM TẢI DANH SÁCH ---
    const loadStudents = async () => {
        try {
            setLoading(true)
            const response = await fetch(`${API_BASE_URL}/Students`)

            if (!response.ok) {
                throw new Error("Không thể kết nối đến Server")
            }

            const data = await response.json()

            const formattedData = data.map((student: any) => ({
                id: student.id,
                fullName: student.fullName,
                dateOfBirth: student.dateOfBirth,
                major: student.major,
                gpa: student.gpa,
            }))

            const sortedData = formattedData.sort((a: Student, b: Student) => a.id - b.id);
            setStudents(sortedData)
            setError(null)
        } catch (err) {
            console.error(err)
            setError("Lỗi: Không thể tải danh sách. Hãy bật Backend trước!")
            setStudents([])
        } finally {
            setLoading(false)
        }
    }

    useEffect(() => {
        loadStudents()
    }, [])

    const filteredStudents = useMemo(() => {
        if (!searchTerm) return students
        const term = searchTerm.toLowerCase()
        return students.filter((s) => s.fullName.toLowerCase().includes(term) || s.major.toLowerCase().includes(term))
    }, [students, searchTerm])

    const paginatedStudents = useMemo(() => {
        const start = (currentPage - 1) * itemsPerPage
        return filteredStudents.slice(start, start + itemsPerPage)
    }, [filteredStudents, currentPage])

    const totalPages = Math.ceil(filteredStudents.length / itemsPerPage)

    const handleAddNew = () => {
        setFormData({
            fullName: "",
            dateOfBirth: "",
            major: "",
            gpa: 0,
        })
        setIsEditMode(false)
        setIsDialogOpen(true)
    }

    const handleEdit = (student: Student) => {
        setFormData(student)
        setIsEditMode(true)
        setIsDialogOpen(true)
    }

    const handleDeleteClick = (id: number) => {
        setSelectedStudentId(id)
        setIsDeleteDialogOpen(true)
    }

    // --- 2. HÀM XÓA ---
    const handleConfirmDelete = async () => {
        if (selectedStudentId) {
            try {
                const response = await fetch(`${API_BASE_URL}/Students/${selectedStudentId}`, {
                    method: 'DELETE',
                })

                if (response.ok) {
                    loadStudents()
                    setIsDeleteDialogOpen(false)
                    setSelectedStudentId(null)
                } else {
                    alert("Xóa thất bại!")
                }
            } catch (error) {
                console.error("Lỗi xóa:", error)
                alert("Lỗi kết nối server!")
            }
        }
    }

    // --- 3. HÀM LƯU (THÊM/SỬA) ---
    const handleSave = async () => {
        if (!formData.fullName.trim()) {
            setError("Vui lòng nhập tên sinh viên")
            return
        }

        // Validate Ngày sinh
        const dateRegex = /^(0[1-9]|[12][0-9]|3[01])\/(0[1-9]|1[012])\/(19|20)\d\d$/;
        if (!formData.dateOfBirth || !dateRegex.test(formData.dateOfBirth)) {
            setError("Vui lòng nhập ngày sinh đúng định dạng dd/MM/yyyy (VD: 01/01/2000)")
            return
        }

        if (!formData.major) {
            setError("Vui lòng chọn ngành học")
            return
        }

        if (formData.gpa < 0 || formData.gpa > 4.0) {
            setError("GPA phải nằm trong khoảng 0.0 - 4.0")
            return
        }

        try {
            const dataToSend = new FormData();
            dataToSend.append('FullName', formData.fullName);
            dataToSend.append('Major', formData.major);
            dataToSend.append('Gpa', formData.gpa.toString());
            dataToSend.append('DateOfBirth', formData.dateOfBirth);

            let response;

            if (isEditMode && formData.id) {
                response = await fetch(`${API_BASE_URL}/Students/${formData.id}`, {
                    method: 'PUT',
                    body: dataToSend
                });
            } else {
                response = await fetch(`${API_BASE_URL}/Students`, {
                    method: 'POST',
                    body: dataToSend
                });
            }

            if (response.ok) {
                loadStudents();
                setIsDialogOpen(false)
                setError(null)
            } else {
                const errorText = await response.text();
                setError("Lỗi từ server: " + errorText);
            }

        } catch (error) {
            console.error("Lỗi lưu:", error);
            setError("Lỗi kết nối đến Server!");
        }
    }

    const handleFormChange = (field: keyof FormData, value: any) => {
        setFormData((prev) => ({
            ...prev,
            [field]: value,
        }))
    }

    const getGpaColor = (gpa: number) => {
        if (gpa >= 3.6) return "bg-green-500/20 text-green-300 border-green-500/50";
        if (gpa >= 3.2) return "bg-blue-500/20 text-blue-300 border-blue-500/50";
        if (gpa >= 2.5) return "bg-orange-500/20 text-orange-300 border-orange-500/50";
        return "bg-red-500/20 text-red-300 border-red-500/50";
    }

    if (loading) {
        return (
            <div className="flex items-center justify-center min-h-screen bg-slate-900">
                <Spinner className="h-12 w-12 text-blue-500" />
            </div>
        )
    }

    return (
        <div className="min-h-screen bg-gradient-to-br from-slate-900 via-slate-800 to-slate-900 p-4 md:p-8">
            <div className="max-w-7xl mx-auto">
                <div className="mb-8">
                    <h1 className="text-4xl font-bold text-white mb-2">Quản Lý Sinh Viên</h1>
                    <p className="text-slate-400">Hệ thống Quảng lý sinh viên</p>
                </div>

                <div className="flex flex-col md:flex-row gap-4 mb-6">
                    <div className="flex-1 relative">
                        <Search className="absolute left-3 top-3 h-5 w-5 text-slate-400" />
                        <Input
                            placeholder="Tìm kiếm theo tên hoặc ngành..."
                            value={searchTerm}
                            onChange={(e) => {
                                setSearchTerm(e.target.value)
                                setCurrentPage(1)
                            }}
                            className="pl-10 bg-slate-800 border-slate-700 text-white placeholder-slate-500"
                        />
                    </div>
                    <Button onClick={handleAddNew} className="bg-blue-600 hover:bg-blue-700 text-white flex items-center gap-2">
                        <Plus className="h-4 w-4" />
                        Thêm Sinh Viên
                    </Button>
                </div>

                {error && <div className="bg-red-900/20 border border-red-700 rounded-lg p-4 mb-6 text-red-200">{error}</div>}

                <div className="bg-slate-800/50 border border-slate-700 rounded-lg overflow-hidden shadow-2xl">
                    <Table>
                        <TableHeader>
                            <TableRow className="border-slate-700 hover:bg-transparent">
                                <TableHead className="text-slate-300 font-semibold">ID</TableHead> {/* Đổi tiêu đề # thành ID */}
                                <TableHead className="text-slate-300 font-semibold">Họ Tên</TableHead>
                                <TableHead className="text-slate-300 font-semibold">Ngày Sinh</TableHead>
                                <TableHead className="text-slate-300 font-semibold">Ngành Học</TableHead>
                                <TableHead className="text-slate-300 font-semibold text-center">GPA (Hệ 4)</TableHead>
                                <TableHead className="text-slate-300 font-semibold text-right">Thao Tác</TableHead>
                            </TableRow>
                        </TableHeader>
                        <TableBody>
                            {paginatedStudents.length > 0 ? (
                                paginatedStudents.map((student) => (
                                    <TableRow key={student.id} className="border-slate-700 hover:bg-slate-700/30 transition-colors">
                                        <TableCell className="text-slate-300 font-semibold">
                                            {/* Đã sửa: Hiển thị ID thật từ Database thay vì số thứ tự trang */}
                                            {student.id}
                                        </TableCell>
                                        <TableCell className="text-slate-100">{student.fullName}</TableCell>
                                        <TableCell className="text-slate-300">{student.dateOfBirth}</TableCell>
                                        <TableCell className="text-slate-300">{student.major}</TableCell>
                                        <TableCell className="text-center">
                                            <Badge variant="outline" className={getGpaColor(student.gpa)}>
                                                {student.gpa.toFixed(2)}
                                            </Badge>
                                        </TableCell>
                                        <TableCell className="text-right flex justify-end gap-2">
                                            <Button
                                                size="sm"
                                                variant="ghost"
                                                onClick={() => handleEdit(student)}
                                                className="text-blue-400 hover:bg-blue-500/20 hover:text-blue-300"
                                            >
                                                <Edit2 className="h-4 w-4" />
                                            </Button>
                                            <Button
                                                size="sm"
                                                variant="ghost"
                                                onClick={() => handleDeleteClick(student.id)}
                                                className="text-red-400 hover:bg-red-500/20 hover:text-red-300"
                                            >
                                                <Trash2 className="h-4 w-4" />
                                            </Button>
                                        </TableCell>
                                    </TableRow>
                                ))
                            ) : (
                                <TableRow className="border-slate-700">
                                    <TableCell colSpan={6} className="text-center text-slate-400 py-8">
                                        Không tìm thấy sinh viên
                                    </TableCell>
                                </TableRow>
                            )}
                        </TableBody>
                    </Table>
                </div>

                {totalPages > 1 && (
                    <div className="flex items-center justify-between mt-6">
                        <div className="text-slate-400 text-sm">
                            Trang {currentPage} / {totalPages} ({filteredStudents.length} kết quả)
                        </div>
                        <div className="flex gap-2">
                            <Button
                                onClick={() => setCurrentPage((p) => Math.max(1, p - 1))}
                                disabled={currentPage === 1}
                                variant="outline"
                                className="border-slate-700 text-slate-300 hover:bg-slate-700"
                            >
                                <ChevronLeft className="h-4 w-4" />
                            </Button>
                            <Button
                                onClick={() => setCurrentPage((p) => Math.min(totalPages, p + 1))}
                                disabled={currentPage === totalPages}
                                variant="outline"
                                className="border-slate-700 text-slate-300 hover:bg-slate-700"
                            >
                                <ChevronRight className="h-4 w-4" />
                            </Button>
                        </div>
                    </div>
                )}
            </div>

            <Dialog open={isDialogOpen} onOpenChange={setIsDialogOpen}>
                <DialogContent className="bg-slate-800 border-slate-700">
                    <DialogHeader>
                        <DialogTitle className="text-white">{isEditMode ? "Cập Nhật" : "Thêm Mới"}</DialogTitle>
                        <DialogDescription className="text-slate-400">
                            Điền thông tin sinh viên vào form dưới đây
                        </DialogDescription>
                    </DialogHeader>

                    <div className="space-y-4">
                        <div>
                            <label className="block text-sm font-semibold text-slate-300 mb-2">Họ Tên</label>
                            <Input
                                placeholder="Ví dụ: Nguyễn Văn A"
                                value={formData.fullName}
                                onChange={(e) => handleFormChange("fullName", e.target.value)}
                                className="bg-slate-700 border-slate-600 text-white placeholder-slate-500"
                            />
                        </div>

                        <div>
                            <label className="block text-sm font-semibold text-slate-300 mb-2">Ngày Sinh</label>
                            <Input
                                placeholder="dd/MM/yyyy (Ví dụ: 01/01/2000)"
                                value={formData.dateOfBirth}
                                onChange={(e) => handleFormChange("dateOfBirth", e.target.value)}
                                className="bg-slate-700 border-slate-600 text-white placeholder-slate-500"
                            />
                        </div>

                        <div>
                            <label className="block text-sm font-semibold text-slate-300 mb-2">Ngành Học</label>
                            <Select value={formData.major} onValueChange={(value) => handleFormChange("major", value)}>
                                <SelectTrigger className="bg-slate-700 border-slate-600 text-white">
                                    <SelectValue placeholder="Chọn ngành học" />
                                </SelectTrigger>
                                <SelectContent className="bg-slate-700 border-slate-600">
                                    {MAJORS.map((major) => (
                                        <SelectItem key={major} value={major} className="text-white hover:bg-slate-600">
                                            {major}
                                        </SelectItem>
                                    ))}
                                </SelectContent>
                            </Select>
                        </div>

                        <div>
                            <label className="block text-sm font-semibold text-slate-300 mb-2">GPA (Thang 4.0)</label>
                            <Input
                                type="number"
                                step="1" // Đã sửa: Bước nhảy là 1 đơn vị
                                min="0"
                                max="4"
                                value={formData.gpa}
                                onChange={(e) => handleFormChange("gpa", Number.parseFloat(e.target.value) || 0)}
                                className="bg-slate-700 border-slate-600 text-white placeholder-slate-500"
                            />
                        </div>
                    </div>

                    <div className="flex justify-end gap-3 mt-6">
                        <Button
                            onClick={() => setIsDialogOpen(false)}
                            variant="outline"
                            className="border-slate-600 text-slate-300 hover:bg-slate-700"
                        >
                            Hủy
                        </Button>
                        <Button onClick={handleSave} className="bg-blue-600 hover:bg-blue-700 text-white">
                            {isEditMode ? "Lưu Thay Đổi" : "Thêm Mới"}
                        </Button>
                    </div>
                </DialogContent>
            </Dialog>

            <AlertDialog open={isDeleteDialogOpen} onOpenChange={setIsDeleteDialogOpen}>
                <AlertDialogContent className="bg-slate-800 border-slate-700">
                    <AlertDialogHeader>
                        <AlertDialogTitle className="text-white">Xác Nhận Xóa</AlertDialogTitle>
                        <AlertDialogDescription className="text-slate-400">
                            Bạn có chắc chắn muốn xóa không? Dữ liệu sẽ mất vĩnh viễn.
                        </AlertDialogDescription>
                    </AlertDialogHeader>
                    <div className="flex justify-end gap-3">
                        <AlertDialogCancel className="border-slate-600 text-slate-300 hover:bg-slate-700">Hủy</AlertDialogCancel>
                        <AlertDialogAction onClick={handleConfirmDelete} className="bg-red-600 hover:bg-red-700 text-white">
                            Xóa Ngay
                        </AlertDialogAction>
                    </div>
                </AlertDialogContent>
            </AlertDialog>
        </div>
    )
}