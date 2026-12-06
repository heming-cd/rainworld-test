using System.Security.Permissions;

#pragma 警告 禁用 CS0618 // SecurityAction.RequestMinimum 已过时。不过，这不适用于模组本身，模组仍然需要它。屏蔽显示其已过时的警告。
[assembly: SecurityPermission(SecurityAction.RequestMinimum, SkipVerification = true)]
# Pragma 警告还原 CS0618