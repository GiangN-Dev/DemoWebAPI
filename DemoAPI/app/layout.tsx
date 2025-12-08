import type { Metadata } from 'next'
import { Geist, Geist_Mono } from 'next/font/google'
import { Analytics } from '@vercel/analytics/next'
import './globals.css'

const _geist = Geist({ subsets: ["latin"] });
const _geistMono = Geist_Mono({ subsets: ["latin"] });

export const metadata: Metadata = {
  title: 'Student Management System',
  description: 'Hệ Thống Quản Lý Sinh Viên',
    icons: {
        icon: [
            {
                url: '/LogoSM.png',
                type: 'image/png',
                sizes: 'any', // Cho biết icon này có thể được sử dụng ở mọi kích thước
            },
        ],
        apple: '/LogoSM.png', // Sử dụng cùng file cho Apple touch icon
    },
}

export default function RootLayout({
  children,
}: Readonly<{
  children: React.ReactNode
}>) {
  return (
    <html lang="en">
      <body className={`font-sans antialiased`}>
        {children}
        <Analytics />
      </body>
    </html>
  )
}
