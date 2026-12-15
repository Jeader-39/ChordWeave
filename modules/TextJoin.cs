// SPDX-License-Identifier: MIT
using System;
public static class TextJoin {
 public static string Merge(string prior,string next){
  if(prior.Length==0)return next;
  if(next.StartsWith(prior,StringComparison.Ordinal))return next;
  if(prior.EndsWith(next,StringComparison.Ordinal))return prior;
  for(int n=Math.Min(8192,Math.Min(prior.Length,next.Length));n>=6;n--)
   if(String.CompareOrdinal(prior,prior.Length-n,next,0,n)==0)return prior+next.Substring(n);
  return prior+next;
 }
}
